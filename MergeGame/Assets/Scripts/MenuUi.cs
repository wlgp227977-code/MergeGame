using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// 시작화면(#76)과 ESC 메뉴(#78)가 같이 쓰는 메뉴 UI 조립 도구.
/// 버튼 모양·글자색을 한곳에서 맞춘다.
/// </summary>
public static class MenuUi
{
    public static readonly Color TextColor = Color.white;
    public static readonly Color OutlineColor = new Color(0.05f, 0.08f, 0.18f, 0.85f);

    public static readonly Color StartColor = new Color32(0x3C, 0xA5, 0x5C, 0xFF);
    public static readonly Color RecordsColor = new Color32(0x3A, 0x7B, 0xD5, 0xFF);
    public static readonly Color OptionsColor = new Color32(0x7A, 0x80, 0x8C, 0xFF);
    public static readonly Color ExitColor = new Color32(0xD0, 0x4A, 0x4A, 0xFF);

    public const float ButtonWidth = 360f;
    public const float ButtonHeight = 72f;
    public const float ButtonGap = 20f;

    static Font font;
    public static Font Font => font != null ? font : font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    /// <summary>1280x720 기준으로 늘어나는 화면 덮개 캔버스를 붙인다.</summary>
    public static Canvas AddCanvas(GameObject go, int sortingOrder = 0)
    {
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 1f;
        go.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    public static void EnsureEventSystem()
    {
        if (EventSystem.current != null || Object.FindFirstObjectByType<EventSystem>() != null) return;
        // 프로젝트 입력이 Input System이므로 그에 맞는 UI 입력 모듈을 쓴다.
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    /// <summary>부모를 꽉 채우는 단색 이미지.</summary>
    public static Image CreateFullScreenImage(Transform parent, string name, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        var image = go.GetComponent<Image>();
        image.color = color;
        return image;
    }

    public static Text CreateText(Transform parent, string name, string content, int size, Color color, Vector2 pos, Vector2 boxSize)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(Outline));
        go.transform.SetParent(parent, false);
        var t = go.GetComponent<Text>();
        t.font = Font;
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

    public static Button CreateButton(Transform parent, string name, string label, Color color, float y, UnityAction onClick)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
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
        t.font = Font;
        t.fontSize = 34;
        t.fontStyle = FontStyle.Bold;
        t.color = TextColor;
        t.alignment = TextAnchor.MiddleCenter;
        t.raycastTarget = false;
        t.text = label;
        return button;
    }

    /// <summary>게임 종료. 에디터에서는 플레이 모드를 끝낸다.</summary>
    public static void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
