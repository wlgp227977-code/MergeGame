using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

/// <summary>
/// 한 판을 조립하고 상태(진행/게임오버)와 재시작을 맡는다.
/// 역할: 드롭 = Dropper, 조각 생성·목록 = PieceSpawner, 머지 판정 = MergeRules, 머지 실행 = MergeResolver,
/// 높이 기록 = HeightSystem, 점수 = ScoreSystem, 게임오버 판정 = GameOverWatcher.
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

    [Tooltip("ESC 메뉴 나무 버튼·메뉴 판 (Assets/Art/TitleButton.png). 비어 있으면 색 버튼으로 그린다")]
    [SerializeField] Sprite menuButtonSprite;

    public State CurrentState { get; private set; } = State.Playing;
    /// <summary>진행 중이고 ESC 메뉴(#78)가 닫혀 있을 때만 true. 블록 투하·머지·높이 갱신은 이 값을 본다.</summary>
    public bool IsPlaying => CurrentState == State.Playing && !IsPaused;
    /// <summary>ESC 메뉴(#78)나 KEYS 팝업(#133)이 열려 있는 동안 true. 시간(Time.timeScale)도 멈춘다.</summary>
    public bool IsPaused => menuOpen || keysOpen;
    public IReadOnlyList<Piece> Pieces => spawner.Pieces;
    public Dropper Dropper { get; private set; }
    public MergeResolver Merger { get; private set; }
    public WeightSystem Weights { get; private set; }
    public CrackSystem Cracks { get; private set; }
    public HeightSystem Height { get; private set; }
    public ScoreSystem Score { get; private set; }
    public StructureSystem Structure { get; private set; }

    GameInput input;
    Hud hud;
    PieceSpawner spawner;
    GameOverWatcher gameOverWatcher;
    PauseMenu pauseMenu;
    KeysMenu keysMenu;
    bool menuOpen;
    bool keysOpen;

    void Awake()
    {
        // 일시정지한 채로 씬을 나갔다 들어와도 시간이 흐르게 한다 (#78)
        Time.timeScale = 1f;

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
        Score = new ScoreSystem(this, Height, Merger, hud);
        gameOverWatcher = new GameOverWatcher(spawner, hud);
        Weights = new WeightSystem(spawner);
        Cracks = new CrackSystem(this, spawner, blockSprite);
        Structure = new StructureSystem(this, spawner, Weights, Height, Cracks, Merger);
        new GameObject("LoadDebugView").AddComponent<LoadDebugView>().Init(spawner, input, this);

        // 화면 (#32): 탑을 따라가는 카메라, 하늘 배경, 최고 높이 표시선
        var cam = Camera.main;
        if (cam != null) cam.gameObject.AddComponent<CameraFollow>().Init(this, input);
        new GameObject("Sky").AddComponent<SkyBackground>().Init(cam);
        new GameObject("BestHeightLine").AddComponent<BestHeightLine>().Init(this, hud, parchmentSprite);

        // 갱신 순서는 StructureSystem이 관리한다.
        Dropper = new GameObject("Dropper").AddComponent<Dropper>();
        Dropper.Init(this, spawner, input, blockSprite);
        new GameObject("HeldPieceView").AddComponent<HeldPieceView>().Init(this, Dropper); // 대기 조각을 HUD 위에 (#173)

        pauseMenu = new GameObject("PauseMenu").AddComponent<PauseMenu>();
        pauseMenu.Init(() => SetPaused(false), menuButtonSprite);

        // KEYS 버튼·키 설정 팝업 (#133): 팝업이 떠 있는 동안 ESC 메뉴처럼 게임을 멈춘다
        keysMenu = new GameObject("KeysMenu").AddComponent<KeysMenu>();
        keysMenu.Init(menuButtonSprite, open =>
        {
            keysOpen = open;
            ApplyTimeScale();
        });
    }

    void OnDestroy()
    {
        // 씬을 떠날 때 멈춘 시간이 다른 씬으로 이어지지 않게 한다
        Time.timeScale = 1f;
    }

    void FixedUpdate()
    {
        if (Structure == null) return;
        Structure.Step(Time.fixedDeltaTime);
        Score.Tick(); // 높이 기록 뒤: 이번 판 최고 높이가 5m 구간을 넘었는지 본다 (#165)
    }

    void Update()
    {
        if (input.Pause.WasPressedThisFrame())
        {
            // KEYS 팝업(#133)이 떠 있으면 ESC는 그것만 닫는다
            if (keysMenu.IsOpen)
            {
                keysMenu.Close();
                return;
            }
            // Options(#95)·RECORDS(#105) 팝업이 떠 있으면 ESC는 그것만 닫고 ESC 메뉴로 돌아간다
            if (IsPaused && pauseMenu.ClosePopup()) return;
            SetPaused(!menuOpen);
            return;
        }

        if (IsPaused) return;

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
        Sfx.Play(Sfx.Sound.GameOver);
        Height.SaveBest();
        Score.SaveBest();
    }

    /// <summary>ESC 메뉴(#78)를 열거나 닫고 시간을 멈추거나 다시 흐르게 한다. 게임오버 중에도 열 수 있다.</summary>
    public void SetPaused(bool paused)
    {
        menuOpen = paused;
        ApplyTimeScale();
        pauseMenu.Show(paused);
    }

    void ApplyTimeScale() => Time.timeScale = IsPaused ? 0f : 1f;

    public void Restart()
    {
        Height?.SaveBest();
        Score?.SaveBest();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
