using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// RECORDS 팝업 (#97): 시작화면과 ESC 메뉴(#105)의 RECORDS 버튼이 새 씬 없이 띄운다.
/// 최고 높이 갱신 기록(HeightRecords)을 최신 것부터 위에 보여 주고, 줄마다 높이와 달성 날짜·시각을 쓴다.
/// 줄이 많으면 마우스 휠·끌기로 넘겨 본다. 판 우측 하단 CLOSE로 닫는다.
/// </summary>
public class RecordsMenu : MonoBehaviour
{
    static readonly Color DimColor = new Color(0.05f, 0.08f, 0.18f, 0.6f);
    static readonly Color TitleColor = new Color32(0xFF, 0xC9, 0x3C, 0xFF); // UI 강조
    static readonly Color PlainBoardColor = new Color32(0x2A, 0x36, 0x52, 0xF2);
    static readonly Color ListArtColor = new Color32(0x4A, 0x2E, 0x18, 0x40); // 나무 판 위 목록 바탕
    static readonly Color ListPlainColor = new Color(0f, 0f, 0f, 0.25f);
    static readonly Color LatestArtColor = new Color32(0xB0, 0x5A, 0x10, 0xFF); // 최신(현재 최고) 줄
    static readonly Color LatestPlainColor = new Color32(0xFF, 0xC9, 0x3C, 0xFF);

    // ESC 메뉴(10)보다 위에 그린다
    const int SortingOrder = 20;

    // 배치 (캔버스 기준 1280x720, 판 가운데 기준)
    static readonly Vector2 BoardPos = new Vector2(0f, 10f);
    static readonly Vector2 BoardSize = new Vector2(640f, 460f);
    const float BoardBorderRefHeight = 80f;
    const float TitleY = 165f;
    const float HeaderY = 114f; // 머리글 글자가 목록 바탕(위 끝 90)에 붙지 않게 띄운다 (#143)
    static readonly Vector2 ListPos = new Vector2(0f, -10f);
    static readonly Vector2 ListSize = new Vector2(540f, 200f);
    const float RowHeight = 40f;
    const int RowFontSize = 24;
    // 열 가운데 x (목록 가운데 기준)
    const float RankX = -225f;
    const float HeightX = -105f;
    const float DateX = 135f;
    static readonly Vector2 ActionButtonSize = new Vector2(150f, 52f);
    const float ActionButtonMargin = 40f;
    const int ActionFontSize = 24;

    GameObject root;
    RectTransform content;
    ScrollRect scroll;
    Text emptyText;
    Color textColor;
    Color latestColor;
    System.Action onClosed;

    public bool IsOpen => root != null && root.activeSelf;

    /// <param name="onClosed">닫힐 때 부를 것 (ESC 메뉴가 숨긴 판을 다시 보이게, #105)</param>
    public void Init(Sprite buttonSprite = null, System.Action onClosed = null)
    {
        this.onClosed = onClosed;
        MenuUi.EnsureEventSystem();
        MenuUi.AddCanvas(gameObject, SortingOrder);

        root = new GameObject("Panel", typeof(RectTransform));
        root.transform.SetParent(transform, false);
        var rt = (RectTransform)root.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;

        // 덮개가 클릭을 받아 뒤의 메뉴로 넘어가지 않게 한다
        MenuUi.CreateFullScreenImage(root.transform, "Dim", DimColor);

        bool art = buttonSprite != null;
        if (art) MenuUi.CreatePlainBoard(root.transform, "Board", buttonSprite, BoardPos, BoardSize, BoardBorderRefHeight);
        else CreateCenteredImage(root.transform, "Board", PlainBoardColor, BoardPos, BoardSize).raycastTarget = false;

        textColor = art ? MenuUi.WoodTextColor : MenuUi.TextColor;
        latestColor = art ? LatestArtColor : LatestPlainColor;

        var title = MenuUi.CreateText(root.transform, "Title", "RECORDS", 56, TitleColor, new Vector2(0f, TitleY), new Vector2(600f, 80f));
        if (art) title.GetComponent<Outline>().effectColor = MenuUi.WoodTextColor;

        CreateCell(root.transform, "RankHeader", "#", new Vector2(RankX + ListPos.x, HeaderY), textColor, TextAnchor.MiddleCenter);
        CreateCell(root.transform, "HeightHeader", "HEIGHT", new Vector2(HeightX + ListPos.x, HeaderY), textColor, TextAnchor.MiddleCenter);
        CreateCell(root.transform, "DateHeader", "DATE", new Vector2(DateX + ListPos.x, HeaderY), textColor, TextAnchor.MiddleCenter);

        CreateList(art ? ListArtColor : ListPlainColor);

        float right = BoardPos.x + BoardSize.x * 0.5f - ActionButtonMargin;
        float y = BoardPos.y - BoardSize.y * 0.5f + ActionButtonMargin + ActionButtonSize.y * 0.5f;
        var close = art
            ? MenuUi.CreateSpriteButton(root.transform, "CloseButton", "CLOSE", buttonSprite, ActionButtonSize, ActionFontSize, y, Close)
            : MenuUi.CreateButton(root.transform, "CloseButton", "CLOSE", MenuUi.ExitColor, y, Close);
        var crt = (RectTransform)close.transform;
        crt.anchoredPosition = new Vector2(right - ActionButtonSize.x * 0.5f, y);
        crt.sizeDelta = ActionButtonSize;
        if (!art) close.GetComponentInChildren<Text>().fontSize = ActionFontSize;

        root.SetActive(false);
    }

    void CreateList(Color background)
    {
        // 목록 바탕이 곧 보이는 창: 밖으로 나간 줄은 잘라 낸다
        var viewport = CreateCenteredImage(root.transform, "List", background, ListPos, ListSize);
        viewport.gameObject.AddComponent<RectMask2D>();

        var contentGo = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        contentGo.transform.SetParent(viewport.transform, false);
        content = (RectTransform)contentGo.transform;
        content.anchorMin = new Vector2(0f, 1f);
        content.anchorMax = new Vector2(1f, 1f);
        content.pivot = new Vector2(0.5f, 1f);
        content.offsetMin = content.offsetMax = Vector2.zero;
        var layout = contentGo.GetComponent<VerticalLayoutGroup>();
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        contentGo.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scroll = viewport.gameObject.AddComponent<ScrollRect>();
        scroll.viewport = viewport.rectTransform;
        scroll.content = content;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = RowHeight;

        emptyText = MenuUi.CreateText(viewport.transform, "Empty", "NO RECORDS YET", RowFontSize, textColor, Vector2.zero, ListSize);
        emptyText.GetComponent<Outline>().enabled = false;
    }

    /// <summary>저장된 기록으로 목록을 다시 채우고 맨 위(최신)부터 보여 준다.</summary>
    public void Open()
    {
        Rebuild();
        root.SetActive(true);
        Canvas.ForceUpdateCanvases();
        scroll.verticalNormalizedPosition = 1f;
    }

    public void Close()
    {
        root.SetActive(false);
        onClosed?.Invoke();
    }

    void Rebuild()
    {
        // 바로 떼어 내야 이번 프레임 레이아웃에 지난 줄이 끼지 않는다
        for (int i = content.childCount - 1; i >= 0; i--)
        {
            var child = content.GetChild(i);
            child.SetParent(null, false);
            Destroy(child.gameObject);
        }

        var entries = HeightRecords.Entries;
        emptyText.gameObject.SetActive(entries.Count == 0);
        for (int i = 0; i < entries.Count; i++)
        {
            var row = new GameObject("Row" + (i + 1), typeof(RectTransform), typeof(LayoutElement));
            row.transform.SetParent(content, false);
            ((RectTransform)row.transform).sizeDelta = new Vector2(0f, RowHeight);
            row.GetComponent<LayoutElement>().preferredHeight = RowHeight;

            var color = i == 0 ? latestColor : textColor;
            var e = entries[i];
            // 줄 안의 글자는 목록 가운데 기준 x에 놓는다 (줄 앵커가 가운데)
            CreateCell(row.transform, "Rank", (i + 1).ToString(), new Vector2(RankX, 0f), color, TextAnchor.MiddleCenter);
            CreateCell(row.transform, "Height", $"{e.height:0.00} m", new Vector2(HeightX, 0f), color, TextAnchor.MiddleCenter);
            CreateCell(row.transform, "Date", e.HasTime ? e.achievedAt : "-", new Vector2(DateX, 0f), color, TextAnchor.MiddleCenter);
        }
    }

    static Text CreateCell(Transform parent, string name, string content, Vector2 pos, Color color, TextAnchor alignment)
    {
        var t = MenuUi.CreateText(parent, name, content, RowFontSize, color, pos, new Vector2(240f, RowHeight));
        t.alignment = alignment;
        t.GetComponent<Outline>().enabled = false;
        return t;
    }

    static Image CreateCenteredImage(Transform parent, string name, Color color, Vector2 pos, Vector2 size)
    {
        var image = MenuUi.CreateFullScreenImage(parent, name, color);
        var rt = image.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return image;
    }
}
