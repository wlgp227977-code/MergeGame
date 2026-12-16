using UnityEngine;

/// <summary>
/// 하늘 배경 (#32, #34): 토대 높이는 연두색, 위로 올라가며 하늘색(SkySkyHeight) → 남색(SkyNavyHeight)으로 바뀌는 세로 그라데이션.
/// 토대에서 SkyNavyHeight(m)까지 그라데이션을 깔고, 그보다 위는 카메라 배경색(남색)이 이어 준다.
/// 텍스처는 실행할 때 만든다 (세로 한 줄짜리 텍스처를 넓게 늘림, 이음새 없음).
/// </summary>
public class SkyBackground : MonoBehaviour
{
    const int TextureHeight = 512;
    const float Width = 60f;
    const float BelowFoundation = 10f; // 토대 아래로도 연두색을 깔아 둔다

    public void Init(Camera cam)
    {
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = GameConfig.SkyTopColor; // 그라데이션 위쪽(그보다 높은 곳)은 남색
        }

        float bottom = GameConfig.FoundationTopY - BelowFoundation;
        float top = GameConfig.FoundationTopY + GameConfig.SkyNavyHeight;

        var tex = new Texture2D(1, TextureHeight, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
            name = "SkyGradient",
        };
        for (int y = 0; y < TextureHeight; y++)
        {
            float worldY = Mathf.Lerp(bottom, top, (y + 0.5f) / TextureHeight);
            tex.SetPixel(0, y, ColorAt(worldY));
        }
        tex.Apply();

        var sprite = Sprite.Create(tex, new Rect(0, 0, 1, TextureHeight), new Vector2(0.5f, 0f), 1f);
        var sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = -100;
        transform.position = new Vector3(0f, bottom, 0f);
        transform.localScale = new Vector3(Width, (top - bottom) / TextureHeight, 1f);
    }

    /// <summary>월드 높이 y의 배경 색. 토대 높이 이하는 연두, SkySkyHeight에서 하늘색, SkyNavyHeight 위는 남색.</summary>
    public static Color ColorAt(float worldY)
    {
        float h = worldY - GameConfig.FoundationTopY;
        if (h <= GameConfig.SkySkyHeight)
            return Color.Lerp(GameConfig.SkyGroundColor, GameConfig.SkyBottomColor, Mathf.Clamp01(h / GameConfig.SkySkyHeight));
        float t = Mathf.Clamp01((h - GameConfig.SkySkyHeight) / (GameConfig.SkyNavyHeight - GameConfig.SkySkyHeight));
        return Color.Lerp(GameConfig.SkyBottomColor, GameConfig.SkyTopColor, t);
    }
}
