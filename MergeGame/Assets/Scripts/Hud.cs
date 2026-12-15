using UnityEngine;
using UnityEngine.UI;

/// <summary>점수·NEXT 라벨·게임오버 문구를 표시하는 런타임 uGUI.</summary>
public class Hud : MonoBehaviour
{
    Text scoreText;
    Text nextLabel;
    Text gameOverText;
    Camera cam;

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

        scoreText = CreateText("Score", font, 40, TextAnchor.UpperLeft);
        var rt = scoreText.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(30f, -24f);
        rt.sizeDelta = new Vector2(500f, 60f);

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

        SetScore(0);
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
        t.color = new Color32(0x2F, 0x3E, 0x46, 0xFF);
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        go.AddComponent<Outline>().effectColor = new Color(1f, 1f, 1f, 0.8f);
        return t;
    }

    public void SetScore(int score) => scoreText.text = $"SCORE  {score}";

    public void ShowGameOver(bool show) => gameOverText.gameObject.SetActive(show);

    void LateUpdate()
    {
        if (cam == null || nextLabel == null) return;
        // NEXT 라벨을 월드 공간의 미리보기 원 위에 맞춘다
        Vector3 world = (Vector3)GameConfig.NextPreviewPos + Vector3.up * 0.9f;
        nextLabel.rectTransform.position = cam.WorldToScreenPoint(world);
    }
}
