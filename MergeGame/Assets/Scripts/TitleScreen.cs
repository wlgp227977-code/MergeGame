using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 시작화면 (#76): 타이틀 두 줄과 GAME START / RECORDS / OPTIONS / EXIT 버튼을 실행 중에 uGUI로 만든다.
/// 이미지는 아직 쓰지 않고 버튼마다 색만 다르게 한다.
/// </summary>
public class TitleScreen : MonoBehaviour
{
    public const string GameSceneName = "MergeGame";

    static readonly Color BackgroundColor = new Color32(0x1E, 0x2A, 0x44, 0xFF);
    static readonly Color TextColor = Color.white;
    static readonly Color OutlineColor = new Color(0.05f, 0.08f, 0.18f, 0.85f);
    static readonly Color SubtitleColor = new Color32(0xFF, 0xD1, 0x4A, 0xFF);

    static readonly Color StartColor = new Color32(0x3C, 0xA5, 0x5C, 0xFF);
    static readonly Color RecordsColor = new Color32(0x3A, 0x7B, 0xD5, 0xFF);
    static readonly Color OptionsColor = new Color32(0x7A, 0x80, 0x8C, 0xFF);
    static readonly Color ExitColor = new Color32(0xD0, 0x4A, 0x4A, 0xFF);

    const float ButtonWidth = 360f;
    const float ButtonHeight = 72f;
    const float ButtonGap = 20f;

    Font font;

    void Awake()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        var cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = BackgroundColor;
        }

        EnsureEventSystem();

        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 1f;
        gameObject.AddComponent<GraphicRaycaster>();

        var bg = new GameObject("Background", typeof(RectTransform), typeof(Image));
        bg.transform.SetParent(transform, false);
        var bgRt = (RectTransform)bg.transform;
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = bgRt.offsetMax = Vector2.zero;
        bg.GetComponent<Image>().color = BackgroundColor;

        CreateText("Title", "Drop & Merge", 72, TextColor, new Vector2(0f, 230f), new Vector2(1000f, 100f));
        CreateText("Subtitle", "BLOCKS!", 96, SubtitleColor, new Vector2(0f, 130f), new Vector2(1000f, 120f));

        float y = 0f;
        CreateButton("GameStartButton", "GAME START", StartColor, y, OnGameStart);
        y -= ButtonHeight + ButtonGap;
        CreateButton("RecordsButton", "RECORDS", RecordsColor, y, null);
        y -= ButtonHeight + ButtonGap;
        CreateButton("OptionsButton", "OPTIONS", OptionsColor, y, null);
        y -= ButtonHeight + ButtonGap;
        CreateButton("ExitButton", "EXIT", ExitColor, y, OnExit);
    }

    static void EnsureEventSystem()
    {
        if (EventSystem.current != null || FindFirstObjectByType<EventSystem>() != null) return;
        // 프로젝트 입력이 Input System이므로 그에 맞는 UI 입력 모듈을 쓴다.
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    Text CreateText(string name, string content, int size, Color color, Vector2 pos, Vector2 boxSize)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(Outline));
        go.transform.SetParent(transform, false);
        var t = go.GetComponent<Text>();
        t.font = font;
        t.fontSize = size;
        t.fontStyle = FontStyle.Bold;
        t.color = color;
        t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        t.text = content;
        var outline = go.GetComponent<Outline>();
        outline.effectColor = OutlineColor;
        outline.effectDistance = new Vector2(3f, -3f);
        var rt = t.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = boxSize;
        return t;
    }

    void CreateButton(string name, string label, Color color, float y, UnityEngine.Events.UnityAction onClick)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(transform, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, y);
        rt.sizeDelta = new Vector2(ButtonWidth, ButtonHeight);

        var image = go.GetComponent<Image>();
        image.color = Color.white; // 실제 색은 버튼 ColorBlock이 곱해서 칠한다

        var button = go.GetComponent<Button>();
        button.targetGraphic = image;
        var colors = button.colors;
        colors.normalColor = color;
        colors.highlightedColor = Color.Lerp(color, Color.white, 0.2f);
        colors.selectedColor = color;
        colors.pressedColor = Color.Lerp(color, Color.black, 0.25f);
        button.colors = colors;
        if (onClick != null) button.onClick.AddListener(onClick);

        var text = new GameObject("Label", typeof(RectTransform), typeof(Text));
        text.transform.SetParent(go.transform, false);
        var trt = (RectTransform)text.transform;
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = trt.offsetMax = Vector2.zero;
        var t = text.GetComponent<Text>();
        t.font = font;
        t.fontSize = 34;
        t.fontStyle = FontStyle.Bold;
        t.color = TextColor;
        t.alignment = TextAnchor.MiddleCenter;
        t.raycastTarget = false;
        t.text = label;
    }

    void OnGameStart()
    {
        SceneManager.LoadScene(GameSceneName);
    }

    void OnExit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
