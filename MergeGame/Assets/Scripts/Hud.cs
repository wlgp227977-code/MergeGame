using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>점수(SCORE/BEST, #165)·높이 기록(CURRENT/BEST HEIGHT)·NEXT 라벨·게임오버 문구·+점수 글자를 표시하는 런타임 uGUI.</summary>
public class Hud : MonoBehaviour
{
    Text heightText;
    Text fallenText;
    Text nextLabel;
    Text gameOverText;
    Camera cam;

    // 하늘색·남색 배경 모두에서 읽히도록 흰 글자 + 짙은 외곽선 (#32)
    static readonly Color TextColor = Color.white;
    static readonly Color OutlineColor = new Color(0.05f, 0.08f, 0.18f, 0.85f);
    static readonly Color WarnColor = new Color32(0xFF, 0x6B, 0x6B, 0xFF);

    // 점수판 뒤 나무 판 (#66, docs/asset-guide.md '배경판'): 글자 폭에 맞춰 가로로 늘린다
    const float BoardPadX = 20f;      // 글자 양옆 여백
    const float BoardRefHeight = 110f; // 이 높이일 때 나무 판 테두리가 원래 비율로 보이게 맞춘다 (두 판 모두 같은 테두리 두께)
    RectTransform heightBoard;
    RectTransform fallenBoard;

    // 머지 단계 한 줄 (#159): BEST HEIGHT 판 아래 가운데에 1등급 → 최종 등급을 ㅁ-ㅁ-ㅁ로 작게 보여준다
    // 크기는 처음 값(아이콘 22, 간격 2)에서 10% 키움 (#161)
    const float ChainIconSize = 24.2f;
    const float ChainSpacing = 2.2f;
    const float ChainDashWidth = 8.8f;
    const float ChainDashThickness = 3.3f;
    const float ChainGap = 6f; // 판 아래 간격
    RectTransform mergeChain;

    // 점수 (#165): 높이 판 첫 줄에 SCORE와 BEST SCORE, 그 아래 두 줄이 높이 기록
    int score, bestScore;
    float currentHeight, bestHeight;
    const float HeightBoardHeight = 140f; // 세 줄 (예전 두 줄은 110). 높이 두 줄이 작아져 152에서 줄임 (#169)
    const int HeightLineFontSize = 28;    // CURRENT/BEST HEIGHT 줄 글자 크기. SCORE 줄(34)보다 작게 (#169)

    // +점수 글자 (#165): 월드 위치에서 떠오르며 사라진다. 카메라가 움직여도 월드 위치를 따라간다
    class Popup
    {
        public Text text;
        public Vector3 world;
        public float age;
        public Color color;
    }
    readonly List<Popup> popups = new List<Popup>();
    static readonly Color BigPopupColor = new Color32(0xFF, 0xC9, 0x3C, 0xFF); // UI 강조색

    Font font;

    public void Init(Sprite boardSprite)
    {
        cam = Camera.main;

        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 1f;

        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // 글자보다 먼저 만들어 뒤에 그린다
        if (boardSprite != null)
        {
            heightBoard = CreateBoard("HeightBoard", boardSprite, new Vector2(0f, 1f), new Vector2(12f, -10f), HeightBoardHeight);
            fallenBoard = CreateBoard("FallenBoard", boardSprite, new Vector2(1f, 1f), new Vector2(-12f, -10f), 74f);
        }

        heightText = CreateText("Height", font, 34, TextAnchor.UpperLeft);
        heightText.lineSpacing = 1.1f;
        var rt = heightText.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(30f, -24f);
        rt.sizeDelta = new Vector2(500f, HeightBoardHeight - 10f);

        CreateMergeChain();

        fallenText = CreateText("Fallen", font, 34, TextAnchor.UpperRight);
        rt = fallenText.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-30f, -24f);
        rt.sizeDelta = new Vector2(400f, 50f);

        nextLabel = CreateText("NextLabel", font, 28, TextAnchor.LowerCenter);
        nextLabel.text = "NEXT";
        nextLabel.rectTransform.sizeDelta = new Vector2(200f, 40f);

        // FALLEN 나무판 바로 아래에는 KEYS 버튼(#133, KeysMenu)이 놓인다 (예전 'R  RESTART' 안내 자리)

        gameOverText = CreateText("GameOver", font, 56, TextAnchor.MiddleCenter);
        rt = gameOverText.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(1000f, 200f);
        gameOverText.text = "GAME OVER\n<size=32>Press R to restart</size>";
        gameOverText.supportRichText = true;
        gameOverText.gameObject.SetActive(false);

        SetHeights(0f, 0f);
        SetFallen(0f, GameConfig.FallenWeightLimit);
    }

    /// <summary>월드 위치를 따라다니는 글자 (위치는 호출한 쪽이 화면 좌표로 맞춘다). 기준점은 정렬 방향 쪽 끝.</summary>
    public Text CreateWorldLabel(string name, int size, TextAnchor anchor)
    {
        var t = CreateText(name, font, size, anchor);
        var rt = t.rectTransform;
        rt.anchorMin = rt.anchorMax = Vector2.zero;
        rt.pivot = anchor == TextAnchor.MiddleRight ? new Vector2(1f, 0.5f) : anchor == TextAnchor.MiddleLeft ? new Vector2(0f, 0.5f) : new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(300f, 40f);
        t.transform.SetAsFirstSibling(); // 게임 오버 문구보다 뒤에 그린다
        return t;
    }

    /// <summary>
    /// 1등급부터 mergeResult를 따라가며 단계 아이콘을 '-'로 잇는다. 판의 자식이라 판 폭이 바뀌어도 가운데에 남는다.
    /// 판이 없으면 높이 글자 영역 아래 가운데에 붙인다.
    /// </summary>
    void CreateMergeChain()
    {
        var parent = heightBoard != null ? heightBoard : heightText.rectTransform;
        var go = new GameObject("MergeChain", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        mergeChain = (RectTransform)go.transform;
        mergeChain.anchorMin = mergeChain.anchorMax = new Vector2(0.5f, 0f);
        mergeChain.pivot = new Vector2(0.5f, 1f);
        mergeChain.anchoredPosition = new Vector2(0f, -ChainGap);

        var row = go.AddComponent<HorizontalLayoutGroup>();
        row.spacing = ChainSpacing;
        row.childAlignment = TextAnchor.MiddleCenter;
        row.childControlWidth = row.childControlHeight = false;
        row.childForceExpandWidth = row.childForceExpandHeight = false;
        var fit = go.AddComponent<ContentSizeFitter>();
        fit.horizontalFit = fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // 순환 데이터여도 멈추도록 단계 수만큼만 따라간다
        int tier = 0;
        for (int i = 0; i < PieceTiers.Count && tier >= 0; i++, tier = PieceTiers.MergeResultOf(tier))
        {
            if (i > 0) AddChainDash();
            AddChainIcon(tier);
        }
    }

    void AddChainIcon(int tier)
    {
        var data = PieceTiers.Get(tier);
        var go = new GameObject(data.materialName, typeof(RectTransform));
        go.transform.SetParent(mergeChain, false);
        var img = go.AddComponent<Image>();
        img.raycastTarget = false;
        img.sprite = data.sprite;
        img.color = data.sprite != null ? Color.white : data.color;
        img.rectTransform.sizeDelta = new Vector2(ChainIconSize, ChainIconSize);
    }

    /// <summary>단계 사이 '-': 글자 대신 검은 막대로 그려 작게 줄여도 굵고 또렷하다 (#161).</summary>
    void AddChainDash()
    {
        var go = new GameObject("Dash", typeof(RectTransform));
        go.transform.SetParent(mergeChain, false);
        var img = go.AddComponent<Image>();
        img.raycastTarget = false;
        img.color = Color.black;
        img.rectTransform.sizeDelta = new Vector2(ChainDashWidth, ChainDashThickness);
    }

    /// <summary>모서리 기준으로 붙는 나무 판. 9-slice로 늘려도 모따기·외곽선 두께가 그대로다.</summary>
    RectTransform CreateBoard(string name, Sprite sprite, Vector2 corner, Vector2 offset, float height)
    {
        var rt = CreateSliced(name, sprite, BoardRefHeight);
        rt.anchorMin = rt.anchorMax = rt.pivot = corner;
        rt.anchoredPosition = offset;
        rt.sizeDelta = new Vector2(200f, height);
        return rt;
    }

    /// <summary>
    /// 월드 위치를 따라다니는 배경판 (위치·폭은 호출한 쪽이 맞춘다). 기준점은 오른쪽 가운데.
    /// 글자는 이 판의 자식으로 넣으면 판 위에 그려진다.
    /// </summary>
    public RectTransform CreateWorldPlate(string name, Sprite sprite, float height)
    {
        var rt = CreateSliced(name, sprite, height);
        rt.anchorMin = rt.anchorMax = Vector2.zero;
        rt.pivot = new Vector2(1f, 0.5f);
        rt.sizeDelta = new Vector2(200f, height);
        rt.SetAsFirstSibling(); // 게임 오버 문구보다 뒤에 그린다
        return rt;
    }

    /// <summary>
    /// 화면 사각형이 점수판(나무 판, 없으면 글자 영역)·머지 단계 줄·NEXT 미리보기와 겹치는지. 겹치면 겹친 판 중 가장 낮은 아래쪽 경계(화면 픽셀)를 돌려준다.
    /// </summary>
    public bool OverlapsPanels(Rect screenRect, out float lowestBottom)
    {
        lowestBottom = float.MaxValue;
        bool hit = false;
        foreach (var panel in new[] { heightBoard != null ? heightBoard : heightText.rectTransform, fallenBoard != null ? fallenBoard : fallenText.rectTransform, mergeChain })
        {
            var r = ScreenRect(panel);
            if (!r.Overlaps(screenRect)) continue;
            hit = true;
            lowestBottom = Mathf.Min(lowestBottom, r.yMin);
        }
        if (cam != null && nextLabel != null)
        {
            var r = NextScreenRect();
            if (r.Overlaps(screenRect))
            {
                hit = true;
                lowestBottom = Mathf.Min(lowestBottom, r.yMin);
            }
        }
        return hit;
    }

    /// <summary>NEXT 영역의 화면 사각형. 카메라·라벨이 없으면 false.</summary>
    public bool TryGetNextScreenRect(out Rect rect)
    {
        bool ok = cam != null && nextLabel != null;
        rect = ok ? NextScreenRect() : default;
        return ok;
    }

    /// <summary>NEXT 라벨 + 미리보기 블록이 차지하는 화면 사각형 (픽셀). 블록 자리는 Dropper와 같은 식으로 구한다.</summary>
    Rect NextScreenRect()
    {
        Vector2 center = GameConfig.NextPreviewPos + Vector2.up * CameraFollow.ViewLift;
        Vector3 a = cam.WorldToScreenPoint(center - Vector2.one * PieceTiers.HalfSize);
        Vector3 b = cam.WorldToScreenPoint(center + Vector2.one * PieceTiers.HalfSize);
        var r = Rect.MinMaxRect(a.x, a.y, b.x, b.y);

        // 라벨은 글자 폭만큼만 (사각형 자체는 200 폭이라 실제 글자보다 넓다). 기준점이 가운데라 가운데로 맞춘다
        var label = ScreenRect(nextLabel.rectTransform);
        float halfText = nextLabel.preferredWidth * 0.5f * UiScale;
        float cx = label.center.x;
        return Rect.MinMaxRect(Mathf.Min(r.xMin, cx - halfText), r.yMin, Mathf.Max(r.xMax, cx + halfText), Mathf.Max(r.yMax, label.yMax));
    }

    /// <summary>캔버스 단위 → 화면 픽셀 배율.</summary>
    public float UiScale => GetComponent<Canvas>().scaleFactor;

    /// <summary>Screen Space - Overlay UI의 화면 사각형 (픽셀, 왼쪽 아래 원점).</summary>
    public static Rect ScreenRect(RectTransform rt)
    {
        var c = new Vector3[4];
        rt.GetWorldCorners(c);
        return Rect.MinMaxRect(c[0].x, c[0].y, c[2].x, c[2].y);
    }

    /// <summary>9-slice 이미지. 늘려도 테두리(모서리·외곽선)는 refHeight 높이일 때의 원래 비율 그대로 보인다.</summary>
    RectTransform CreateSliced(string name, Sprite sprite, float refHeight)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(transform, false);
        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        img.raycastTarget = false;
        // 테두리 픽셀이 화면에서 차지하는 크기 = border × refPPU / (spritePPU × 배율)
        float refPpu = GetComponent<Canvas>().referencePixelsPerUnit;
        img.pixelsPerUnitMultiplier = refPpu * sprite.rect.height / (sprite.pixelsPerUnit * refHeight);
        return img.rectTransform;
    }

    /// <summary>나무 판 가로 폭을 글자 폭 + 여백에 맞춘다. 판은 화면 모서리에서 12, 글자는 30 떨어져 있다.</summary>
    static void FitBoard(RectTransform board, Text text)
    {
        if (board == null) return;
        board.sizeDelta = new Vector2(text.preferredWidth + (30f - 12f) + BoardPadX, board.sizeDelta.y);
    }

    Text CreateText(string name, Font font, int size, TextAnchor anchor)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(transform, false);
        var t = go.AddComponent<Text>();
        t.font = font;
        t.fontSize = size;
        t.alignment = anchor;
        t.color = TextColor;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        go.AddComponent<Outline>().effectColor = OutlineColor;
        return t;
    }

    /// <summary>단위 m, 소수점 둘째 자리 (예: 3.25 m). 최고 기록 줄은 UI 강조색 #FFC93C (docs/asset-guide.md).</summary>
    public void SetHeights(float current, float best)
    {
        currentHeight = current;
        bestHeight = best;
        RefreshBoard();
    }

    /// <summary>이번 판 점수와 저장된 최고 점수 (#165). 세 자리마다 쉼표.</summary>
    public void SetScore(int current, int best)
    {
        score = current;
        bestScore = best;
        RefreshBoard();
    }

    void RefreshBoard()
    {
        heightText.text =
            $"SCORE  {score:N0}   <color=#FFC93C>BEST  {bestScore:N0}</color>\n" +
            $"<size={HeightLineFontSize}>CURRENT HEIGHT  {currentHeight:0.00} m</size>\n" +
            $"<size={HeightLineFontSize}><color=#FFC93C>BEST HEIGHT  {bestHeight:0.00} m</color></size>";
        FitBoard(heightBoard, heightText);
    }

    /// <summary>월드 위치에 +점수 글자를 띄운다 (#165). big은 높이 보너스용으로 더 크고 강조색이다.</summary>
    public void ShowScorePopup(Vector2 world, string content, bool big)
    {
        var t = CreateWorldLabel("ScorePopup", big ? 40 : 30, TextAnchor.MiddleCenter);
        t.text = content;
        var popup = new Popup { text = t, world = world, color = big ? BigPopupColor : TextColor };
        popups.Add(popup);
        PlacePopup(popup);
    }

    void PlacePopup(Popup p)
    {
        float k = Mathf.Clamp01(p.age / GameConfig.ScorePopupLifetime);
        Vector3 at = p.world + Vector3.up * (GameConfig.ScorePopupRise * k);
        p.text.rectTransform.position = cam != null ? cam.WorldToScreenPoint(at) : at;
        var c = p.color;
        c.a = 1f - k * k; // 끝에서 빠르게 흐려진다
        p.text.color = c;
    }

    void UpdatePopups()
    {
        for (int i = popups.Count - 1; i >= 0; i--)
        {
            var p = popups[i];
            p.age += Time.deltaTime;
            if (p.age >= GameConfig.ScorePopupLifetime)
            {
                Destroy(p.text.gameObject);
                popups.RemoveAt(i);
                continue;
            }
            PlacePopup(p);
        }
    }

    /// <summary>떨어진 무게 합 (예: FALLEN 12 / 30). 한계의 70% 이상이면 붉게 표시한다.</summary>
    public void SetFallen(float fallen, float limit)
    {
        fallenText.text = $"FALLEN  {fallen:0.#} / {limit:0.#}";
        fallenText.color = fallen >= limit * 0.7f ? WarnColor : TextColor;
        FitBoard(fallenBoard, fallenText);
    }

    public void ShowGameOver(bool show) => gameOverText.gameObject.SetActive(show);

    void LateUpdate()
    {
        UpdatePopups();
        if (cam == null || nextLabel == null) return;
        // NEXT 라벨을 월드 공간의 미리보기 원 위에 맞춘다
        Vector3 world = (Vector3)GameConfig.NextPreviewPos + Vector3.up * (0.9f + CameraFollow.ViewLift);
        nextLabel.rectTransform.position = cam.WorldToScreenPoint(world);
    }
}
