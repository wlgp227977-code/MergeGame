using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

/// <summary>
/// 한 판을 조립하고 상태(진행/게임오버)와 재시작을 맡는다.
/// 역할: 드롭 = Dropper, 조각 생성·목록 = PieceSpawner, 머지 판정 = MergeRules, 머지 실행 = MergeResolver,
/// 점수 = ScoreKeeper, 게임오버 판정 = GameOverWatcher.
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

    public State CurrentState { get; private set; } = State.Playing;
    public bool IsPlaying => CurrentState == State.Playing;
    public int Score => scoreKeeper.Score;
    public IReadOnlyList<Piece> Pieces => spawner.Pieces;
    public Dropper Dropper { get; private set; }
    public MergeResolver Merger { get; private set; }
    public WeightSystem Weights { get; private set; }
    public CrackSystem Cracks { get; private set; }

    GameInput input;
    Hud hud;
    PieceSpawner spawner;
    ScoreKeeper scoreKeeper;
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
        hud.Init();

        Merger = new MergeResolver(this, spawner);
        scoreKeeper = new ScoreKeeper(hud, Merger);
        gameOverWatcher = new GameOverWatcher(spawner);
        Weights = new WeightSystem(spawner);
        Cracks = new CrackSystem(this, spawner, blockSprite);
        new GameObject("LoadDebugView").AddComponent<LoadDebugView>().Init(spawner, input);

        // [변형 자리] 높이(HeightSystem)는 여기서 붙이고,
        // 머지 → 낙하 → 하중 재계산 → 균열·파괴 → 연쇄 머지 갱신 순서(docs/game-design.md 7장)도 여기서 관리한다.
        Dropper = new GameObject("Dropper").AddComponent<Dropper>();
        Dropper.Init(this, spawner, input, blockSprite);
    }

    void FixedUpdate()
    {
        if (Merger == null) return;
        // 갱신 순서(docs/game-design.md 7장): 머지 → (물리: 낙하·충돌) → 하중 재계산 → 균열·파괴
        Merger.Tick();
        Weights.Tick();
        Cracks.Tick(Time.fixedDeltaTime);
    }

    void Update()
    {
        if (input.Restart.WasPressedThisFrame())
        {
            Restart();
            return;
        }

        if (!IsPlaying) return;

        spawner.DespawnOutOfBounds();
        if (gameOverWatcher.IsOverLimit()) SetGameOver();
    }

    void SetGameOver()
    {
        CurrentState = State.GameOver;
        hud.ShowGameOver(true);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
