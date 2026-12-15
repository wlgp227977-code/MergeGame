using System.Collections;
using UnityEngine;

/// <summary>머지 효과: 합쳐지는 두 조각 주위가 하얀색으로 짧고 약하게 반짝인다.</summary>
public class MergeFlash : MonoBehaviour
{
    Sprite glow;

    public void Init(MergeResolver merges, Sprite glowSprite)
    {
        glow = glowSprite;
        merges.Merged += OnMerged;
    }

    void OnMerged(MergeInfo info)
    {
        float size = info.SourceRadius * 2f * GameConfig.MergeFlashScale;
        StartCoroutine(Flash(info.SourceA, size));
        StartCoroutine(Flash(info.SourceB, size));
    }

    IEnumerator Flash(Vector2 position, float size)
    {
        var go = new GameObject("MergeFlash");
        go.transform.SetParent(transform, false);
        go.transform.position = position;
        go.transform.localScale = Vector3.one * size;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = glow;
        sr.sortingOrder = 70;

        for (float t = 0f; t < GameConfig.MergeFlashDuration; t += Time.deltaTime)
        {
            float k = t / GameConfig.MergeFlashDuration;
            sr.color = new Color(1f, 1f, 1f, GameConfig.MergeFlashAlpha * (1f - k));
            yield return null;
        }
        Destroy(go);
    }
}
