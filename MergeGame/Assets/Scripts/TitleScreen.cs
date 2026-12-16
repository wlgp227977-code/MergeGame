using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 시작화면 (#76): 타이틀 두 줄과 GAME START / RECORDS / OPTIONS / EXIT 버튼을 실행 중에 uGUI로 만든다.
/// 이미지는 아직 쓰지 않고 버튼마다 색만 다르게 한다. 버튼 모양은 MenuUi가 맞춘다.
/// </summary>
public class TitleScreen : MonoBehaviour
{
    public const string GameSceneName = "MergeGame";

    static readonly Color BackgroundColor = new Color32(0x1E, 0x2A, 0x44, 0xFF);
    static readonly Color SubtitleColor = new Color32(0xFF, 0xD1, 0x4A, 0xFF);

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
        MenuUi.CreateFullScreenImage(transform, "Background", BackgroundColor);

        MenuUi.CreateText(transform, "Title", "Drop & Merge", 72, MenuUi.TextColor, new Vector2(0f, 230f), new Vector2(1000f, 100f));
        MenuUi.CreateText(transform, "Subtitle", "BLOCKS!", 96, SubtitleColor, new Vector2(0f, 130f), new Vector2(1000f, 120f));

        const float step = MenuUi.ButtonHeight + MenuUi.ButtonGap;
        MenuUi.CreateButton(transform, "GameStartButton", "GAME START", MenuUi.StartColor, 0f, OnGameStart);
        MenuUi.CreateButton(transform, "RecordsButton", "RECORDS", MenuUi.RecordsColor, -step, null);
        MenuUi.CreateButton(transform, "OptionsButton", "OPTIONS", MenuUi.OptionsColor, -step * 2f, null);
        MenuUi.CreateButton(transform, "ExitButton", "EXIT", MenuUi.ExitColor, -step * 3f, MenuUi.QuitGame);
    }

    void OnGameStart()
    {
        SceneManager.LoadScene(GameSceneName);
    }
}
