using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// KEYS 버튼과 키 설정 팝업 (#133).
/// 버튼은 게임 화면 오른쪽 위 FALLEN 판 바로 아래(예전 'R  RESTART' 안내 자리)에 붙어 있고,
/// 누르면 ESC 메뉴와 같은 나무 판 위에 쓸 수 있는 키를 보여 준다. 판 우측 하단 CLOSE나 ESC로 닫는다.
/// 나무 버튼 그림이 없으면 색 버튼·단색 판으로 그린다. 여닫을 때 일시정지는 GameManager가 맡는다.
/// </summary>
public class KeysMenu : MonoBehaviour
{
    static readonly Color DimColor = new Color(0.05f, 0.08f, 0.18f, 0.6f);
    static readonly Color TitleColor = new Color32(0xFF, 0xC9, 0x3C, 0xFF); // UI 강조
    static readonly Color PlainBoardColor = new Color32(0x2A, 0x36, 0x52, 0xF2);
    static readonly Color KeyArtColor = new Color32(0xB0, 0x5A, 0x10, 0xFF); // 나무 판 위 키 이름
    static readonly Color KeyPlainColor = new Color32(0xFF, 0xC9, 0x3C, 0xFF);

    // HUD(0) 위, ESC 메뉴(10) 아래: 메뉴가 열리면 덮개가 버튼을 가린다
    const int ButtonSortingOrder = 5;
    // ESC 메뉴(10)보다 위
    const int PopupSortingOrder = 20;

    // KEYS 버튼 (캔버스 기준 1280x720, 오른쪽 위 기준). FALLEN 판(위에서 10~84, 오른쪽 12)에 오른쪽 끝을 맞춘다.
    static readonly Vector2 HudButtonPos = new Vector2(-12f, -92f);
    static readonly Vector2 HudButtonSize = new Vector2(120f, 44f);
    const int HudButtonFontSize = 22;

    // 팝업 배치 (판 가운데 기준)
    static readonly Vector2 BoardPos = new Vector2(0f, 10f);
    static readonly Vector2 BoardSize = new Vector2(680f, 540f);
    const float BoardBorderRefHeight = 80f;
    const float TitleY = 205f;
    const float FirstRowY = 128f;
    const float RowHeight = 36f;
    const int RowFontSize = 24;
    const float ColumnGap = 20f; // 키 열 오른쪽 끝 ~ 설명 열 왼쪽 끝
    const float ColumnSplitX = 15f; // 키 이름이 설명보다 길어 가운데보다 오른쪽에서 나눈다
    static readonly Vector2 ActionButtonSize = new Vector2(150f, 52f);
    const float ActionButtonMargin = 40f;
    const int ActionFontSize = 24;

    static readonly (string key, string action)[] Keys =
    {
        ("MOUSE", "AIM"),
        ("LEFT CLICK / E", "DROP BLOCK"),
        ("UP / DOWN", "MOVE CAMERA"),
        ("MOUSE AT TOP / BOTTOM", "MOVE CAMERA"),
        ("SPACE", "RESET CAMERA"),
        ("R", "RESTART"),
        ("ESC", "MENU"),
        ("F1", "SHOW LOADS (DEBUG)"),
    };

    GameObject root;
    System.Action<bool> onToggled;

    public bool IsOpen => root != null && root.activeSelf;

    /// <param name="onToggled">팝업이 열리면 true, 닫히면 false로 부른다 (일시정지용)</param>
    public void Init(Sprite buttonSprite, System.Action<bool> onToggled)
    {
        this.onToggled = onToggled;
        MenuUi.EnsureEventSystem();
        bool art = buttonSprite != null;

        CreateHudButton(buttonSprite, art);

        var popup = new GameObject("KeysPopup");
        popup.transform.SetParent(transform, false);
        MenuUi.AddCanvas(popup, PopupSortingOrder);

        root = new GameObject("Panel", typeof(RectTransform));
        root.transform.SetParent(popup.transform, false);
        var rt = (RectTransform)root.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;

        // 덮개가 클릭을 받아 뒤의 게임으로 넘어가지 않게 한다
        MenuUi.CreateFullScreenImage(root.transform, "Dim", DimColor);

        if (art) MenuUi.CreateSlicedPanel(root.transform, "Board", buttonSprite, BoardPos, BoardSize, BoardBorderRefHeight);
        else
        {
            var board = MenuUi.CreateFullScreenImage(root.transform, "Board", PlainBoardColor);
            var brt = board.rectTransform;
            brt.anchorMin = brt.anchorMax = brt.pivot = new Vector2(0.5f, 0.5f);
            brt.anchoredPosition = BoardPos;
            brt.sizeDelta = BoardSize;
            board.raycastTarget = false;
        }

        var title = MenuUi.CreateText(root.transform, "Title", "KEYS", 56, TitleColor, new Vector2(0f, TitleY), new Vector2(600f, 80f));
        if (art) title.GetComponent<Outline>().effectColor = MenuUi.WoodTextColor;

        var keyColor = art ? KeyArtColor : KeyPlainColor;
        var actionColor = art ? MenuUi.WoodTextColor : MenuUi.TextColor;
        for (int i = 0; i < Keys.Length; i++)
        {
            float y = FirstRowY - RowHeight * i;
            CreateCell("Key" + i, Keys[i].key, new Vector2(ColumnSplitX - ColumnGap * 0.5f, y), keyColor, TextAnchor.MiddleRight, new Vector2(1f, 0.5f));
            CreateCell("Action" + i, Keys[i].action, new Vector2(ColumnSplitX + ColumnGap * 0.5f, y), actionColor, TextAnchor.MiddleLeft, new Vector2(0f, 0.5f));
        }

        float right = BoardPos.x + BoardSize.x * 0.5f - ActionButtonMargin;
        float by = BoardPos.y - BoardSize.y * 0.5f + ActionButtonMargin + ActionButtonSize.y * 0.5f;
        var close = art
            ? MenuUi.CreateSpriteButton(root.transform, "CloseButton", "CLOSE", buttonSprite, ActionButtonSize, ActionFontSize, by, Close)
            : MenuUi.CreateButton(root.transform, "CloseButton", "CLOSE", MenuUi.ExitColor, by, Close);
        var crt = (RectTransform)close.transform;
        crt.anchoredPosition = new Vector2(right - ActionButtonSize.x * 0.5f, by);
        crt.sizeDelta = ActionButtonSize;
        if (!art) close.GetComponentInChildren<Text>().fontSize = ActionFontSize;

        root.SetActive(false);
    }

    void CreateHudButton(Sprite buttonSprite, bool art)
    {
        var hud = new GameObject("KeysButtonCanvas");
        hud.transform.SetParent(transform, false);
        MenuUi.AddCanvas(hud, ButtonSortingOrder);

        var button = art
            ? MenuUi.CreateSpriteButton(hud.transform, "KeysButton", "KEYS", buttonSprite, HudButtonSize, HudButtonFontSize, 0f, Open)
            : MenuUi.CreateButton(hud.transform, "KeysButton", "KEYS", MenuUi.OptionsColor, 0f, Open);
        var rt = (RectTransform)button.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
        rt.anchoredPosition = HudButtonPos;
        rt.sizeDelta = HudButtonSize;
        if (!art) button.GetComponentInChildren<Text>().fontSize = HudButtonFontSize;
        // 화살표 키(카메라 이동)가 UI 이동으로 쓰이지 않게 한다
        button.navigation = new Navigation { mode = Navigation.Mode.None };
    }

    Text CreateCell(string name, string content, Vector2 pos, Color color, TextAnchor alignment, Vector2 pivot)
    {
        var t = MenuUi.CreateText(root.transform, name, content, RowFontSize, color, pos, new Vector2(300f, RowHeight));
        t.alignment = alignment;
        t.rectTransform.pivot = pivot;
        t.GetComponent<Outline>().enabled = false;
        return t;
    }

    public void Open()
    {
        if (IsOpen) return;
        Deselect();
        root.SetActive(true);
        onToggled?.Invoke(true);
    }

    public void Close()
    {
        if (!IsOpen) return;
        Deselect();
        root.SetActive(false);
        onToggled?.Invoke(false);
    }

    /// <summary>눌린 버튼이 선택된 채로 남으면 Space(카메라 원위치)가 그 버튼을 다시 누르므로 선택을 푼다.</summary>
    static void Deselect()
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }
}
