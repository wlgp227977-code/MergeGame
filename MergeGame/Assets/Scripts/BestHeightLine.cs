using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 최고 높이 표시선 (#32): 이번 플레이의 최고 높이(RunBest, #69) 위치에 토대보다 넓은 가로 점선을 긋고,
/// 왼쪽 끝에 높이(m)를 양피지 위에 적는다 (#66). 저장된 전체 기록(HUD의 BEST HEIGHT)은 따르지 않는다.
/// 이번 플레이 기록이 갱신되면 함께 올라가고, 무너져도 그 자리에 남는다. 기록이 0이면(시작 직후) 숨긴다.
/// </summary>
public class BestHeightLine : MonoBehaviour
{
    GameManager game;
    Camera cam;
    Text label;
    GameObject dashes;

    // 라벨 뒤 양피지 (#66): 라벨 글자 폭에 맞춰 가로로 늘린다
    const float PlateHeight = 56f;
    const float PlatePadX = 30f;  // 글자 양옆 여백 (말린 양 끝 포함)
    static readonly Color PlateTextColor = new Color32(0x7A, 0x5A, 0x32, 0xFF); // 양피지 외곽선색: 밝은 종이 위에서 읽히게
    RectTransform plate;
    RectTransform Anchor => plate != null ? plate : label.rectTransform; // 화면 위치를 맞출 대상

    Hud hud;
    const float PanelGap = 6f; // 점수판 아래로 비켜 갈 때 띄우는 간격 (캔버스 단위)

    public void Init(GameManager owner, Hud hud, Sprite parchment)
    {
        game = owner;
        this.hud = hud;
        cam = Camera.main;

        dashes = new GameObject("Dashes");
        dashes.transform.SetParent(transform, false);
        var tex = Texture2D.whiteTexture;
        var sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width);

        float half = GameConfig.BestLineHalfWidth;
        float step = GameConfig.BestLineDash + GameConfig.BestLineGap;
        for (float x = -half + GameConfig.BestLineDash * 0.5f; x <= half; x += step)
        {
            var dash = new GameObject("Dash");
            dash.transform.SetParent(dashes.transform, false);
            dash.transform.localPosition = new Vector3(x, 0f, 0f);
            dash.transform.localScale = new Vector3(GameConfig.BestLineDash, GameConfig.BestLineThickness, 1f);
            var sr = dash.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = GameConfig.BestLineColor;
            sr.sortingOrder = 60;
        }

        label = hud.CreateWorldLabel("BestLabel", 26, TextAnchor.MiddleRight);
        if (parchment != null)
        {
            plate = hud.CreateWorldPlate("BestPlate", parchment, PlateHeight);
            label.transform.SetParent(plate, false); // 판의 자식 = 판 위에 그린다
            var rt = label.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            label.alignment = TextAnchor.MiddleCenter;
            label.fontStyle = FontStyle.Bold;
            label.color = PlateTextColor;
            var outline = label.GetComponent<Outline>();
            if (outline != null) Destroy(outline); // 하늘 위 글자용 짙은 외곽선은 종이 위에서는 빼낸다
        }
        Refresh();
    }

    void LateUpdate() => Refresh();

    void Refresh()
    {
        if (game == null || game.Height == null) return;

        float best = game.Height.RunBest;
        bool show = best > 0.005f;
        if (dashes.activeSelf != show) dashes.SetActive(show);
        var anchor = Anchor;
        if (anchor.gameObject.activeSelf != show) anchor.gameObject.SetActive(show);
        if (!show) return;

        float y = GameConfig.FoundationTopY + best;
        transform.position = new Vector3(0f, y, 0f);
        label.text = $"BEST {best:0.00} m";
        if (plate != null) plate.sizeDelta = new Vector2(label.preferredWidth + PlatePadX * 2f, PlateHeight);
        if (cam != null) Place(anchor, y);
    }

    /// <summary>
    /// 라벨(양피지) 자리: 표시선 왼쪽 끝 → 점수판과 겹치면 오른쪽 끝 → NEXT에 걸리면 NEXT 오른쪽 옆
    /// → 그래도 겹치면 왼쪽 끝에서 겹친 판(머지 단계 줄 포함) 아래로 내린다.
    /// </summary>
    void Place(RectTransform anchor, float y)
    {
        float x = GameConfig.BestLineHalfWidth + 0.15f;
        Vector3 left = cam.WorldToScreenPoint(new Vector3(-x, y, 0f));
        Vector3 right = cam.WorldToScreenPoint(new Vector3(x, y, 0f));

        SetSide(anchor, left, true);
        if (!hud.OverlapsPanels(Hud.ScreenRect(anchor), out _)) return;

        SetSide(anchor, right, false);
        if (!hud.OverlapsPanels(Hud.ScreenRect(anchor), out _)) return;

        // 오른쪽 끝이 NEXT 미리보기에 걸리면 같은 높이에서 NEXT 오른쪽 옆으로 비킨다. 화면 밖으로 나가거나 다른 판에 걸리면 포기
        if (hud.TryGetNextScreenRect(out Rect next) && next.Overlaps(Hud.ScreenRect(anchor)))
        {
            anchor.position = new Vector3(next.xMax + PanelGap * hud.UiScale, right.y, 0f);
            var r = Hud.ScreenRect(anchor);
            if (r.xMax <= Screen.width && !hud.OverlapsPanels(r, out _)) return;
        }

        // 판 아래로 내린 자리가 다시 다른 판(머지 단계 줄 등)에 걸릴 수 있어 안 겹칠 때까지 내린다 (판 개수만큼이면 충분)
        SetSide(anchor, left, true);
        for (int i = 0; i < 3 && hud.OverlapsPanels(Hud.ScreenRect(anchor), out float bottom); i++)
        {
            float halfHeight = Hud.ScreenRect(anchor).height * 0.5f;
            anchor.position = new Vector3(left.x, bottom - PanelGap * hud.UiScale - halfHeight, 0f);
        }
    }

    /// <summary>왼쪽 끝이면 판의 오른쪽을, 오른쪽 끝이면 판의 왼쪽을 표시선 끝에 붙인다.</summary>
    void SetSide(RectTransform anchor, Vector3 screenPos, bool leftSide)
    {
        anchor.pivot = new Vector2(leftSide ? 1f : 0f, 0.5f);
        if (plate == null) label.alignment = leftSide ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft; // 글자만 있을 때는 표시선 쪽으로 붙인다
        anchor.position = screenPos;
    }
}
