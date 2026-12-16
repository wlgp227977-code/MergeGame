using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 시작화면 (#76): 배경·제목 간판·GAME START / RECORDS / OPTIONS / EXIT 버튼을 실행 중에 uGUI로 만든다.
/// 그림(배경·간판·나무 버튼·버튼 뒤 나무 판)은 셋업이 연결한다. 그림이 비어 있으면 예전처럼 단색 배경·글자 제목·색 버튼으로 그린다.
/// </summary>
public class TitleScreen : MonoBehaviour
{
    public const string GameSceneName = "MergeGame";

    static readonly Color BackgroundColor = new Color32(0x1E, 0x2A, 0x44, 0xFF);
    static readonly Color SubtitleColor = new Color32(0xFF, 0xD1, 0x4A, 0xFF);

    // 그림을 쓸 때의 배치 (캔버스 기준 1280x720)
    const float LogoWidth = 560f;
    const float LogoCenterY = 200f;
    static readonly Vector2 ArtButtonSize = new Vector2(300f, 60f);
    const float ArtButtonGap = 14f;
    const float ArtButtonTopY = 30f;
    const int ArtButtonFontSize = 28;
    const float BoardPadding = 22f;       // 버튼 줄 바깥으로 나무 판이 나오는 여백
    const float BoardBorderRefHeight = 120f; // ESC 메뉴와 같은 테두리 굵기

    [SerializeField] Sprite backgroundSprite;
    [SerializeField] Sprite logoSprite;
    [SerializeField] Sprite buttonSprite;
    [SerializeField] Sprite boardSprite; // 버튼 뒤 나무 판 (점수판·ESC 메뉴와 같은 UIBoard)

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

        // 버튼 뒤 나무 판: 제목 간판보다 먼저 그려 간판이 판 윗변에 살짝 걸치게 한다
        if (buttonSprite != null && boardSprite != null)
        {
            float step = ArtButtonSize.y + ArtButtonGap;
            float top = ArtButtonTopY + ArtButtonSize.y * 0.5f + BoardPadding;
            float bottom = ArtButtonTopY - step * 3f - ArtButtonSize.y * 0.5f - BoardPadding;
            var size = new Vector2(ArtButtonSize.x + BoardPadding * 2f + 20f, top - bottom);
            MenuUi.CreateSlicedPanel(transform, "Board", boardSprite, new Vector2(0f, (top + bottom) * 0.5f), size, BoardBorderRefHeight);
        }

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
            CreateArtButton("RecordsButton", "RECORDS", ArtButtonTopY - step, null);
            CreateArtButton("OptionsButton", "OPTIONS", ArtButtonTopY - step * 2f, null);
            CreateArtButton("ExitButton", "EXIT", ArtButtonTopY - step * 3f, MenuUi.QuitGame);
        }
        else
        {
            const float step = MenuUi.ButtonHeight + MenuUi.ButtonGap;
            MenuUi.CreateButton(transform, "GameStartButton", "GAME START", MenuUi.StartColor, 0f, OnGameStart);
            MenuUi.CreateButton(transform, "RecordsButton", "RECORDS", MenuUi.RecordsColor, -step, null);
            MenuUi.CreateButton(transform, "OptionsButton", "OPTIONS", MenuUi.OptionsColor, -step * 2f, null);
            MenuUi.CreateButton(transform, "ExitButton", "EXIT", MenuUi.ExitColor, -step * 3f, MenuUi.QuitGame);
        }
    }

    void CreateArtButton(string name, string label, float y, UnityEngine.Events.UnityAction onClick)
    {
        MenuUi.CreateSpriteButton(transform, name, label, buttonSprite, ArtButtonSize, ArtButtonFontSize, y, onClick);
    }

    void OnGameStart()
    {
        SceneManager.LoadScene(GameSceneName);
    }
}
