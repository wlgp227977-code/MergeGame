using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 최고 높이 표시선 (#32): BEST HEIGHT 위치에 토대보다 넓은 가로 점선을 긋고, 왼쪽 끝에 높이(m)를 적는다.
/// 기록이 갱신되면 함께 올라가고, 저장된 기록이 있으면 시작할 때부터 보인다. 기록이 0이면 숨긴다.
/// </summary>
public class BestHeightLine : MonoBehaviour
{
    GameManager game;
    Camera cam;
    Text label;
    GameObject dashes;

    public void Init(GameManager owner, Hud hud)
    {
        game = owner;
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
        Refresh();
    }

    void LateUpdate() => Refresh();

    void Refresh()
    {
        if (game == null || game.Height == null) return;

        float best = game.Height.Best;
        bool show = best > 0.005f;
        if (dashes.activeSelf != show) dashes.SetActive(show);
        if (label.gameObject.activeSelf != show) label.gameObject.SetActive(show);
        if (!show) return;

        float y = GameConfig.FoundationTopY + best;
        transform.position = new Vector3(0f, y, 0f);
        label.text = $"BEST {best:0.00} m";
        if (cam != null) label.rectTransform.position = cam.WorldToScreenPoint(new Vector3(-GameConfig.BestLineHalfWidth - 0.15f, y, 0f));
    }
}
