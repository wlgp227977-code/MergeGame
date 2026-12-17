using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Options 팝업 (#95): 시작화면·ESC 메뉴의 OPTIONS 버튼이 새 씬 없이 띄운다.
/// 배경음악·효과음 전체 볼륨 슬라이더와 전체 뮤트 토글(#149)을 두고, 바꾸는 동안 바로 들려준다.
/// 판 우측 하단의 SAVE는 바꾼 값을 저장하고 닫고, CANCEL(또는 ESC)은 바꾼 값을 되돌리고 닫는다.
/// </summary>
public class OptionsMenu : MonoBehaviour
{
    static readonly Color DimColor = new Color(0.05f, 0.08f, 0.18f, 0.6f);
    static readonly Color TitleColor = new Color32(0xFF, 0xC9, 0x3C, 0xFF); // UI 강조
    static readonly Color PlainBoardColor = new Color32(0x2A, 0x36, 0x52, 0xF2);
    static readonly Color TrackColor = new Color32(0x4A, 0x2E, 0x18, 0xFF);
    static readonly Color FillColor = new Color32(0xFF, 0xC9, 0x3C, 0xFF);
    static readonly Color HandleColor = new Color32(0xFF, 0xF4, 0xDC, 0xFF);

    // ESC 메뉴(10)보다 위에 그린다
    const int SortingOrder = 20;

    // 배치 (캔버스 기준 1280x720, 판 가운데 기준)
    static readonly Vector2 BoardPos = new Vector2(0f, 10f);
    static readonly Vector2 BoardSize = new Vector2(600f, 400f);
    const float BoardBorderRefHeight = 80f;
    const float TitleY = 140f;
    const float BgmRowY = 60f;
    const float SfxRowY = 0f;
    const float MuteRowY = -60f;
    const float LabelX = -165f;
    const float SliderX = 45f;
    const float ValueX = 225f;
    static readonly Vector2 SliderSize = new Vector2(240f, 18f);
    static readonly Vector2 MuteButtonSize = new Vector2(110f, 44f);
    const int MuteFontSize = 22;
    static readonly Vector2 ActionButtonSize = new Vector2(150f, 52f);
    const float ActionButtonGap = 12f;
    const float ActionButtonMargin = 40f; // 판 오른쪽·아래 끝에서 떨어진 거리
    const int ActionFontSize = 24;

    GameObject root;
    Slider bgmSlider;
    Slider sfxSlider;
    Text bgmValue;
    Text sfxValue;
    Text muteLabel;
    Action onClosed;

    public bool IsOpen => root != null && root.activeSelf;

    public void Init(Sprite buttonSprite = null)
    {
        MenuUi.EnsureEventSystem();
        MenuUi.AddCanvas(gameObject, SortingOrder);

        root = new GameObject("Panel", typeof(RectTransform));
        root.transform.SetParent(transform, false);
        var rt = (RectTransform)root.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;

        // 덮개가 클릭을 받아 뒤의 메뉴·게임으로 넘어가지 않게 한다
        MenuUi.CreateFullScreenImage(root.transform, "Dim", DimColor);

        bool art = buttonSprite != null;
        if (art)
        {
            MenuUi.CreatePlainBoard(root.transform, "Board", buttonSprite, BoardPos, BoardSize, BoardBorderRefHeight);
        }
        else
        {
            var board = MenuUi.CreateFullScreenImage(root.transform, "Board", PlainBoardColor);
            var brt = board.rectTransform;
            brt.anchorMin = brt.anchorMax = brt.pivot = new Vector2(0.5f, 0.5f);
            brt.anchoredPosition = BoardPos;
            brt.sizeDelta = BoardSize;
            board.raycastTarget = false;
        }

        Color textColor = art ? MenuUi.WoodTextColor : MenuUi.TextColor;

        var title = MenuUi.CreateText(root.transform, "Title", "OPTIONS", 56, TitleColor, new Vector2(0f, TitleY), new Vector2(600f, 80f));
        if (art) title.GetComponent<Outline>().effectColor = MenuUi.WoodTextColor;

        bgmSlider = CreateRow("Bgm", "MUSIC", BgmRowY, textColor, v => { VolumeSettings.Bgm = v; RefreshValues(); }, out bgmValue);
        sfxSlider = CreateRow("Sfx", "SOUND FX", SfxRowY, textColor, v => { VolumeSettings.Sfx = v; RefreshValues(); }, out sfxValue);
        // 효과음은 손을 뗄 때 한 번 들려줘 크기를 가늠하게 한다
        AddReleaseSound(sfxSlider.gameObject);
        CreateMuteRow(buttonSprite, textColor);

        // 판 우측 하단: [SAVE] [CANCEL]
        float right = BoardPos.x + BoardSize.x * 0.5f - ActionButtonMargin;
        float y = BoardPos.y - BoardSize.y * 0.5f + ActionButtonMargin + ActionButtonSize.y * 0.5f;
        float cancelX = right - ActionButtonSize.x * 0.5f;
        float saveX = cancelX - ActionButtonSize.x - ActionButtonGap;
        CreateActionButton("SaveButton", "SAVE", buttonSprite, MenuUi.StartColor, new Vector2(saveX, y), OnSave);
        CreateActionButton("CancelButton", "CANCEL", buttonSprite, MenuUi.ExitColor, new Vector2(cancelX, y), Cancel);

        root.SetActive(false);
    }

    Slider CreateRow(string name, string label, float y, Color textColor, UnityEngine.Events.UnityAction<float> onChanged, out Text valueText)
    {
        var labelText = MenuUi.CreateText(root.transform, name + "Label", label, 28, textColor, new Vector2(LabelX, y), new Vector2(170f, 40f));
        labelText.alignment = TextAnchor.MiddleLeft;
        labelText.GetComponent<Outline>().enabled = false;

        var slider = MenuUi.CreateSlider(root.transform, name + "Slider", new Vector2(SliderX, y), SliderSize,
            TrackColor, FillColor, HandleColor, 1f, onChanged);

        valueText = MenuUi.CreateText(root.transform, name + "Value", "100", 26, textColor, new Vector2(ValueX, y), new Vector2(70f, 40f));
        valueText.alignment = TextAnchor.MiddleRight;
        valueText.GetComponent<Outline>().enabled = false;
        return slider;
    }

    // MUTE ALL [ON/OFF]: 토글 버튼은 슬라이더 왼쪽 끝에 맞춰 둔다
    void CreateMuteRow(Sprite sprite, Color textColor)
    {
        var labelText = MenuUi.CreateText(root.transform, "MuteLabel", "MUTE ALL", 28, textColor, new Vector2(LabelX, MuteRowY), new Vector2(170f, 40f));
        labelText.alignment = TextAnchor.MiddleLeft;
        labelText.GetComponent<Outline>().enabled = false;

        var pos = new Vector2(SliderX - SliderSize.x * 0.5f + MuteButtonSize.x * 0.5f, MuteRowY);
        Button button = sprite != null
            ? MenuUi.CreateSpriteButton(root.transform, "MuteButton", "OFF", sprite, MuteButtonSize, MuteFontSize, pos.y, ToggleMute)
            : MenuUi.CreateButton(root.transform, "MuteButton", "OFF", MenuUi.OptionsColor, pos.y, ToggleMute);
        var rt = (RectTransform)button.transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = MuteButtonSize;
        muteLabel = button.GetComponentInChildren<Text>();
        if (sprite == null) muteLabel.fontSize = MuteFontSize;
    }

    void ToggleMute()
    {
        VolumeSettings.Muted = !VolumeSettings.Muted;
        RefreshValues();
    }

    void CreateActionButton(string name, string label, Sprite sprite, Color color, Vector2 pos, UnityEngine.Events.UnityAction onClick)
    {
        Button button = sprite != null
            ? MenuUi.CreateSpriteButton(root.transform, name, label, sprite, ActionButtonSize, ActionFontSize, pos.y, onClick)
            : MenuUi.CreateButton(root.transform, name, label, color, pos.y, onClick);
        var rt = (RectTransform)button.transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = ActionButtonSize;
        if (sprite == null) button.GetComponentInChildren<Text>().fontSize = ActionFontSize;
    }

    static void AddReleaseSound(GameObject go)
    {
        var trigger = go.AddComponent<EventTrigger>();
        var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
        entry.callback.AddListener(_ => Sfx.Play(Sfx.Sound.Drop));
        trigger.triggers.Add(entry);
    }

    /// <summary>저장된 값으로 슬라이더를 맞추고 띄운다. 닫히면 onClosed를 부른다.</summary>
    public void Open(Action onClosed = null)
    {
        this.onClosed = onClosed;
        VolumeSettings.Revert(); // 혹시 남은 미저장 값이 있으면 버리고 저장값에서 시작한다
        bgmSlider.SetValueWithoutNotify(VolumeSettings.Bgm);
        sfxSlider.SetValueWithoutNotify(VolumeSettings.Sfx);
        RefreshValues();
        root.SetActive(true);
    }

    /// <summary>바꾼 값을 되돌리고 닫는다. CANCEL 버튼과 ESC가 쓴다.</summary>
    public void Cancel()
    {
        if (!IsOpen) return;
        VolumeSettings.Revert();
        Close();
    }

    void OnSave()
    {
        VolumeSettings.Save();
        Close();
    }

    void Close()
    {
        root.SetActive(false);
        var callback = onClosed;
        onClosed = null;
        callback?.Invoke();
    }

    void RefreshValues()
    {
        bgmValue.text = Mathf.RoundToInt(VolumeSettings.Bgm * 100f).ToString();
        sfxValue.text = Mathf.RoundToInt(VolumeSettings.Sfx * 100f).ToString();
        muteLabel.text = VolumeSettings.Muted ? "ON" : "OFF";
    }

    void OnDestroy()
    {
        // 저장하지 않고 씬을 떠나면 미리 듣던 값을 버린다
        if (IsOpen) VolumeSettings.Revert();
    }
}
