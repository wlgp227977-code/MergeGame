using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 시작화면 (#76): 배경·제목 간판·GAME START / RECORDS / OPTIONS / EXIT 버튼을 실행 중에 uGUI로 만든다.
/// RECORDS는 기록 팝업(#97), OPTIONS는 볼륨 팝업(#95)을 띄운다.
/// 그림(배경·간판·나무 버튼)은 셋업이 연결한다. 그림이 비어 있으면 예전처럼 단색 배경·글자 제목·색 버튼으로 그린다.
/// </summary>
public class TitleScreen : MonoBehaviour
{
    public const string GameSceneName = "MergeGame";
    public const string TitleSceneName = "Title";

    static readonly Color BackgroundColor = new Color32(0x1E, 0x2A, 0x44, 0xFF);
    static readonly Color SubtitleColor = new Color32(0xFF, 0xD1, 0x4A, 0xFF);

    // 그림을 쓸 때의 배치 (캔버스 기준 1280x720)
    const float LogoWidth = 560f;
    const float LogoCenterY = 190f;
    static readonly Vector2 ArtButtonSize = new Vector2(300f, 60f);
    const float ArtButtonGap = 14f;
    const float ArtButtonTopY = 30f;
    const int ArtButtonFontSize = 28;

    [SerializeField] Sprite backgroundSprite;
    [SerializeField] Sprite logoSprite;
    [SerializeField] Sprite buttonSprite;

    void Awake()
    {
        var cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = BackgroundColor;
        }

        MenuUi.EnsureEventSystem();
        MenuUi.AddCanvas(gameObject);

        if (backgroundSprite != null) MenuUi.CreateCoverImage(transform, "Background", backgroundSprite);
        else MenuUi.CreateFullScreenImage(transform, "Background", BackgroundColor);

        if (logoSprite != null)
        {
            MenuUi.CreatePicture(transform, "Logo", logoSprite, new Vector2(0f, LogoCenterY), LogoWidth);
        }
        else
        {
            MenuUi.CreateText(transform, "Title", "Drop & Merge", 72, MenuUi.TextColor, new Vector2(0f, 230f), new Vector2(1000f, 100f));
            MenuUi.CreateText(transform, "Subtitle", "BLOCKS!", 96, SubtitleColor, new Vector2(0f, 130f), new Vector2(1000f, 120f));
        }

        if (buttonSprite != null)
        {
            float step = ArtButtonSize.y + ArtButtonGap;
            CreateArtButton("GameStartButton", "GAME START", ArtButtonTopY, OnGameStart);
            CreateArtButton("RecordsButton", "RECORDS", ArtButtonTopY - step, OpenRecords);
            CreateArtButton("OptionsButton", "OPTIONS", ArtButtonTopY - step * 2f, OpenOptions);
            CreateArtButton("ExitButton", "EXIT", ArtButtonTopY - step * 3f, MenuUi.QuitGame);
        }
        else
        {
            const float step = MenuUi.ButtonHeight + MenuUi.ButtonGap;
            MenuUi.CreateButton(transform, "GameStartButton", "GAME START", MenuUi.StartColor, 0f, OnGameStart);
            MenuUi.CreateButton(transform, "RecordsButton", "RECORDS", MenuUi.RecordsColor, -step, OpenRecords);
            MenuUi.CreateButton(transform, "OptionsButton", "OPTIONS", MenuUi.OptionsColor, -step * 2f, OpenOptions);
            MenuUi.CreateButton(transform, "ExitButton", "EXIT", MenuUi.ExitColor, -step * 3f, MenuUi.QuitGame);
        }
    }

    void CreateArtButton(string name, string label, float y, UnityEngine.Events.UnityAction onClick)
    {
        MenuUi.CreateSpriteButton(transform, name, label, buttonSprite, ArtButtonSize, ArtButtonFontSize, y, onClick);
    }

    // OPTIONS 버튼이 띄우는 팝업 (#95). 처음 누를 때 만든다.
    OptionsMenu options;

    void OpenOptions()
    {
        if (options == null)
        {
            options = new GameObject("OptionsMenu").AddComponent<OptionsMenu>();
            options.Init(buttonSprite);
        }
        options.Open();
    }

    // RECORDS 버튼이 띄우는 팝업 (#97). 처음 누를 때 만든다.
    RecordsMenu records;

    void OpenRecords()
    {
        if (records == null)
        {
            records = new GameObject("RecordsMenu").AddComponent<RecordsMenu>();
            records.Init(buttonSprite);
        }
        records.Open();
    }

    void OnGameStart()
    {
        SceneManager.LoadScene(GameSceneName);
    }
}
