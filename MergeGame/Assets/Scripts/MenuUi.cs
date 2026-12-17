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
    public static readonly Color WoodTextColor = new Color32(0x6E, 0x45, 0x24, 0xFF); // 나무 버튼 글자: 1 나무 외곽선 색
    public static readonly Color PlankColor = new Color32(0xD9, 0xA0, 0x66, 0xFF); // 나무 판 그림(TitleButton)의 판자 바탕색 (#137)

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
        var go = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(RoundOutline)); // 끊기지 않는 외곽선 (#163)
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
        go.AddComponent<ButtonSfx>(); // hover·click 효과음 (#89)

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

    /// <summary>
    /// 나무 버튼: 그림을 Sliced로 늘려 원래 색 그대로 그리고, 글자는 나무 외곽선 갈색으로 쓴다.
    /// 마우스를 올리면 원래 밝기로, 누르면 살짝 어둡게 한다.
    /// </summary>
    public static Button CreateSpriteButton(Transform parent, string name, string label, Sprite sprite, Vector2 size, int fontSize, float y, UnityAction onClick)
    {
        var button = CreateButton(parent, name, label, Color.white, y, onClick);
        ((RectTransform)button.transform).sizeDelta = size;

        var image = (Image)button.targetGraphic;
        // 테두리(나무 틀·못)가 버튼 높이에 맞춰 원래 비율대로 보이게
        SetSliced(image, sprite, size.y);

        var colors = button.colors;
        // 꼭짓점 색은 1을 넘을 수 없으므로 평소를 살짝 낮춰 두고, 올리면 원래 색으로 밝아지게 한다.
        colors.normalColor = colors.selectedColor = new Color(0.93f, 0.93f, 0.93f, 1f);
        colors.highlightedColor = Color.white;
        colors.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
        button.colors = colors;

        var t = button.GetComponentInChildren<Text>();
        t.fontSize = fontSize;
        t.color = WoodTextColor;
        return button;
    }

    /// <summary>
    /// 9-slice로 그린다. 테두리는 이미지 높이가 refHeight일 때의 원래 비율 그대로 보인다.
    /// 테두리 화면 크기 = border × refPPU / (spritePPU × 배율)
    /// </summary>
    public static void SetSliced(Image image, Sprite sprite, float refHeight)
    {
        image.sprite = sprite;
        image.type = Image.Type.Sliced;
        float refPpu = image.canvas != null ? image.canvas.referencePixelsPerUnit : 100f;
        image.pixelsPerUnitMultiplier = refPpu * sprite.rect.height / (sprite.pixelsPerUnit * refHeight);
    }

    /// <summary>가운데 놓는 9-slice 판 (메뉴 뒤 나무 판 등). 클릭은 받지 않는다.</summary>
    public static Image CreateSlicedPanel(Transform parent, string name, Sprite sprite, Vector2 pos, Vector2 size, float refHeight)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var image = go.GetComponent<Image>();
        image.raycastTarget = false;
        SetSliced(image, sprite, refHeight);
        return image;
    }

    /// <summary>
    /// 글자를 많이 올리는 메뉴 판 (#137): 나무 판 그림의 테두리(틀·못)만 그리고,
    /// 안쪽은 짙은 나무결 줄 없이 판자 바탕색 단색으로 채워 글자가 잘 보이게 한다.
    /// </summary>
    public static Image CreatePlainBoard(Transform parent, string name, Sprite sprite, Vector2 pos, Vector2 size, float refHeight)
    {
        // 바탕은 틀보다 먼저 만들어 뒤에 그린다. 틀 안쪽 절반까지만 넣어 둥근 바깥 모서리로 삐져나오지 않게 한다.
        float scale = refHeight / sprite.rect.height;
        var b = sprite.border * scale * 0.5f; // x 왼쪽, y 아래, z 오른쪽, w 위
        var fill = CreateFullScreenImage(parent, name + "Fill", PlankColor);
        fill.raycastTarget = false;
        var rt = fill.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size - new Vector2(b.x + b.z, b.y + b.w);
        rt.anchoredPosition = pos + new Vector2(b.x - b.z, b.y - b.w) * 0.5f;

        var frame = CreateSlicedPanel(parent, name, sprite, pos, size, refHeight);
        frame.fillCenter = false;
        return frame;
    }

    /// <summary>
    /// 0~1 가로 슬라이더 (#95). 막대·채움·손잡이를 단색 이미지로 그린다.
    /// pos는 부모 가운데 기준, size는 막대 크기. 손잡이는 막대보다 조금 높다.
    /// </summary>
    public static Slider CreateSlider(Transform parent, string name, Vector2 pos, Vector2 size,
        Color trackColor, Color fillColor, Color handleColor, float value, UnityAction<float> onChanged)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Slider));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        var track = CreateFullScreenImage(go.transform, "Background", trackColor);

        float handleWidth = size.y * 1.4f;
        float halfHandle = handleWidth * 0.5f;

        // 채움·손잡이 영역은 손잡이 반 폭만큼 안쪽에서 움직여 양 끝에서 막대 밖으로 나가지 않게 한다
        var fillArea = CreateStretchRect(go.transform, "Fill Area", new Vector2(halfHandle, 0f), new Vector2(-halfHandle, 0f));
        var fill = CreateFullScreenImage(fillArea, "Fill", fillColor);
        fill.raycastTarget = false;
        // 채움은 왼쪽 끝 막대까지 이어 보이게 한다
        fill.rectTransform.offsetMin = new Vector2(-halfHandle, 0f);
        fill.rectTransform.offsetMax = new Vector2(halfHandle, 0f);

        var handleArea = CreateStretchRect(go.transform, "Handle Slide Area", new Vector2(halfHandle, 0f), new Vector2(-halfHandle, 0f));
        var handle = CreateFullScreenImage(handleArea, "Handle", handleColor);
        var hrt = handle.rectTransform;
        hrt.offsetMin = new Vector2(0f, -size.y * 0.4f);
        hrt.offsetMax = new Vector2(0f, size.y * 0.4f);
        hrt.sizeDelta = new Vector2(handleWidth, hrt.sizeDelta.y);
        var outline = handle.gameObject.AddComponent<Outline>();
        outline.effectColor = OutlineColor;
        outline.effectDistance = new Vector2(2f, -2f);

        var slider = go.GetComponent<Slider>();
        slider.targetGraphic = handle;
        slider.fillRect = fill.rectTransform;
        slider.handleRect = hrt;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.SetValueWithoutNotify(value);
        var colors = slider.colors;
        colors.normalColor = colors.selectedColor = new Color(0.93f, 0.93f, 0.93f, 1f);
        colors.highlightedColor = Color.white;
        colors.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
        slider.colors = colors;
        // 키보드·패드 이동이 슬라이더를 건드리지 않게 한다 (메뉴는 마우스로 쓴다)
        slider.navigation = new Navigation { mode = Navigation.Mode.None };
        if (onChanged != null) slider.onValueChanged.AddListener(onChanged);

        track.raycastTarget = true; // 막대 아무 곳이나 눌러도 값이 옮겨지게
        return slider;
    }

    /// <summary>
    /// 체크박스 토글 (#151): 단색 네모 칸 안에 막대 두 개로 체크(✓)를 그린다.
    /// pos는 부모 가운데 기준, size는 칸 한 변. 값은 SetCheckbox로 알림 없이 맞춘다.
    /// </summary>
    public static Toggle CreateCheckbox(Transform parent, string name, Vector2 pos, float size,
        Color boxColor, Color checkColor, UnityAction<bool> onChanged)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Toggle));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(size, size);

        var box = go.GetComponent<Image>();
        box.color = boxColor;
        var outline = go.AddComponent<Outline>();
        outline.effectColor = OutlineColor;
        outline.effectDistance = new Vector2(2f, -2f);

        // 체크: 꺾이는 점에서 짧은 막대는 왼쪽 위로, 긴 막대는 오른쪽 위로 뻗는다
        var check = new GameObject(CheckName, typeof(RectTransform));
        check.transform.SetParent(go.transform, false);
        var corner = new Vector2(-0.1f, -0.2f) * size;
        float thickness = Mathf.Max(3f, size * 0.14f);
        CreateCheckStroke(check.transform, "Short", corner, size * 0.3f, thickness, 135f, checkColor);
        CreateCheckStroke(check.transform, "Long", corner, size * 0.62f, thickness, 50f, checkColor);
        check.SetActive(false);

        var toggle = go.GetComponent<Toggle>();
        toggle.targetGraphic = box;
        toggle.graphic = null; // 체크는 막대 둘이라 직접 켜고 끈다
        toggle.SetIsOnWithoutNotify(false);
        var colors = toggle.colors;
        colors.normalColor = colors.selectedColor = new Color(0.93f, 0.93f, 0.93f, 1f);
        colors.highlightedColor = Color.white;
        colors.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
        toggle.colors = colors;
        toggle.navigation = new Navigation { mode = Navigation.Mode.None };
        toggle.onValueChanged.AddListener(on => check.SetActive(on));
        if (onChanged != null) toggle.onValueChanged.AddListener(onChanged);
        go.AddComponent<ButtonSfx>();
        return toggle;
    }

    /// <summary>CreateCheckbox로 만든 토글의 값과 체크 표시를 알림 없이 맞춘다.</summary>
    public static void SetCheckbox(Toggle toggle, bool on)
    {
        toggle.SetIsOnWithoutNotify(on);
        toggle.transform.Find(CheckName).gameObject.SetActive(on);
    }

    const string CheckName = "Check";

    static void CreateCheckStroke(Transform parent, string name, Vector2 corner, float length, float thickness, float angle, Color color)
    {
        var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent, false);
        image.color = color;
        image.raycastTarget = false;
        var rt = image.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        // 두께 반만큼 꺾이는 점 뒤로 물려 두 막대가 빈틈없이 만나게 한다
        rt.sizeDelta = new Vector2(length + thickness * 0.5f, thickness);
        rt.pivot = new Vector2(thickness * 0.5f / rt.sizeDelta.x, 0.5f);
        rt.anchoredPosition = corner;
        rt.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    static RectTransform CreateStretchRect(Transform parent, string name, Vector2 offsetMin, Vector2 offsetMax)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
        return rt;
    }

    /// <summary>화면을 비율 그대로 덮는 그림 (남는 쪽은 잘림).</summary>
    public static Image CreateCoverImage(Transform parent, string name, Sprite sprite)
    {
        var image = CreateFullScreenImage(parent, name, Color.white);
        image.sprite = sprite;
        image.raycastTarget = false;
        var fitter = image.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = sprite.rect.width / sprite.rect.height;
        return image;
    }

    /// <summary>원래 비율 그대로 놓는 그림. 크기는 폭으로 정한다.</summary>
    public static Image CreatePicture(Transform parent, string name, Sprite sprite, Vector2 pos, float width)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(width, width * sprite.rect.height / sprite.rect.width);
        var image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.raycastTarget = false;
        return image;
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
