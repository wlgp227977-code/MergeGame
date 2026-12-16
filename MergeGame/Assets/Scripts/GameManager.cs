using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

/// <summary>
/// 한 판을 조립하고 상태(진행/게임오버)와 재시작을 맡는다.
/// 역할: 드롭 = Dropper, 조각 생성·목록 = PieceSpawner, 머지 판정 = MergeRules, 머지 실행 = MergeResolver,
/// 높이 기록 = HeightSystem, 게임오버 판정 = GameOverWatcher.
/// </summary>
public class GameManager : MonoBehaviour
{
    public enum State { Playing, GameOver }

    [Tooltip("자재 등급 표 (Assets/Data/MaterialTable.asset)")]
    [SerializeField] MaterialTable materialTable;

    [Tooltip("공용 블록 프리팹 (Assets/Prefabs/Piece.prefab)")]
    [SerializeField] Piece piecePrefab;

    [Tooltip("다음 블록 미리보기에 쓸 블록 스프라이트")]
    [FormerlySerializedAs("circleSprite")]
    [SerializeField] Sprite blockSprite;

    [Tooltip("점수판 뒤에 까는 나무 판 (Assets/Art/UIBoard.png). 비어 있으면 글자만 그린다")]
    [SerializeField] Sprite uiBoardSprite;

    [Tooltip("BEST 표시선 라벨 뒤에 까는 양피지 (Assets/Art/Parchment.png). 비어 있으면 글자만 그린다")]
    [SerializeField] Sprite parchmentSprite;

    public State CurrentState { get; private set; } = State.Playing;
    public bool IsPlaying => CurrentState == State.Playing;
    public IReadOnlyList<Piece> Pieces => spawner.Pieces;
    public Dropper Dropper { get; private set; }
    public MergeResolver Merger { get; private set; }
    public WeightSystem Weights { get; private set; }
    public CrackSystem Cracks { get; private set; }
    public HeightSystem Height { get; private set; }
    public StructureSystem Structure { get; private set; }

    GameInput input;
    Hud hud;
    PieceSpawner spawner;
    GameOverWatcher gameOverWatcher;

    void Awake()
    {
        if (materialTable == null || piecePrefab == null || blockSprite == null)
        {
            Debug.LogError("GameManager: materialTable/piecePrefab/blockSprite가 비어 있습니다. MergeGame > Setup Scene & Prefabs 메뉴로 다시 셋업하세요.", this);
            enabled = false;
            return;
        }

        PieceTiers.Use(materialTable);
        input = gameObject.AddComponent<GameInput>();
        spawner = new PieceSpawner(this, piecePrefab);

        hud = new GameObject("HUD").AddComponent<Hud>();
        hud.Init(uiBoardSprite);

        Merger = new MergeResolver(this, spawner);
        Height = new HeightSystem(this, spawner, hud);
        gameOverWatcher = new GameOverWatcher(spawner, hud);
        Weights = new WeightSystem(spawner);
        Cracks = new CrackSystem(this, spawner, blockSprite);
        Structure = new StructureSystem(this, spawner, Weights, Height, Cracks, Merger);
        new GameObject("LoadDebugView").AddComponent<LoadDebugView>().Init(spawner, input);

        // 화면 (#32): 탑을 따라가는 카메라, 하늘 배경, 최고 높이 표시선
        var cam = Camera.main;
        if (cam != null) cam.gameObject.AddComponent<CameraFollow>().Init(this, input);
        new GameObject("Sky").AddComponent<SkyBackground>().Init(cam);
        new GameObject("BestHeightLine").AddComponent<BestHeightLine>().Init(this, hud, parchmentSprite);

        // 갱신 순서는 StructureSystem이 관리한다.
        Dropper = new GameObject("Dropper").AddComponent<Dropper>();
        Dropper.Init(this, spawner, input, blockSprite);
    }

    void FixedUpdate()
    {
        if (Structure == null) return;
        Structure.Step(Time.fixedDeltaTime);
    }

    void Update()
    {
        if (input.Restart.WasPressedThisFrame())
        {
            Restart();
            return;
        }

        if (!IsPlaying) return;

        if (gameOverWatcher.IsOver) SetGameOver();
    }

    void SetGameOver()
    {
        CurrentState = State.GameOver;
        hud.ShowGameOver(true);
        Height.SaveBest();
    }

    public void Restart()
    {
        Height?.SaveBest();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
