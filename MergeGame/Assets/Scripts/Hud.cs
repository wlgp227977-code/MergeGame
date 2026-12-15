using UnityEngine;
using UnityEngine.UI;

/// <summary>높이 기록(CURRENT/BEST HEIGHT)·NEXT 라벨·게임오버 문구를 표시하는 런타임 uGUI.</summary>
public class Hud : MonoBehaviour
{
    Text heightText;
    Text fallenText;
    Text nextLabel;
    Text gameOverText;
    Camera cam;

    static readonly Color TextColor = new Color32(0x2F, 0x3E, 0x46, 0xFF);

    public void Init()
    {
        cam = Camera.main;

        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 1f;

        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        heightText = CreateText("Height", font, 34, TextAnchor.UpperLeft);
        heightText.lineSpacing = 1.1f;
        var rt = heightText.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(30f, -24f);
        rt.sizeDelta = new Vector2(500f, 100f);

        fallenText = CreateText("Fallen", font, 34, TextAnchor.UpperRight);
        rt = fallenText.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-30f, -24f);
        rt.sizeDelta = new Vector2(400f, 50f);

        nextLabel = CreateText("NextLabel", font, 28, TextAnchor.LowerCenter);
        nextLabel.text = "NEXT";
        nextLabel.rectTransform.sizeDelta = new Vector2(200f, 40f);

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

    Text CreateText(string name, Font font, int size, TextAnchor anchor)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(transform, false);
        var t = go.AddComponent<Text>();
        t.font = font;
        t.fontSize = size;
        t.alignment = anchor;
        // 밝은 연두 배경·파스텔 조각 위에서도 읽히도록 짙은 글자 + 흰 외곽선
        t.color = TextColor;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        go.AddComponent<Outline>().effectColor = new Color(1f, 1f, 1f, 0.8f);
        return t;
    }

    /// <summary>단위 m, 소수점 둘째 자리 (예: 3.25 m).</summary>
    public void SetHeights(float current, float best) =>
        heightText.text = $"CURRENT HEIGHT  {current:0.00} m\nBEST HEIGHT  {best:0.00} m";

    /// <summary>떨어진 무게 합 (예: FALLEN 12 / 50). 한계의 70% 이상이면 붉게 표시한다.</summary>
    public void SetFallen(float fallen, float limit)
    {
        fallenText.text = $"FALLEN  {fallen:0.#} / {limit:0.#}";
        fallenText.color = fallen >= limit * 0.7f ? (Color)new Color32(0xC0, 0x30, 0x30, 0xFF) : TextColor;
    }

    public void ShowGameOver(bool show) => gameOverText.gameObject.SetActive(show);

    void LateUpdate()
    {
        if (cam == null || nextLabel == null) return;
        // NEXT 라벨을 월드 공간의 미리보기 원 위에 맞춘다
        Vector3 world = (Vector3)GameConfig.NextPreviewPos + Vector3.up * 0.9f;
        nextLabel.rectTransform.position = cam.WorldToScreenPoint(world);
    }
}
