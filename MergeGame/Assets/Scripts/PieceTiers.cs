using UnityEngine;

/// <summary>
/// 자재 등급 데이터의 접근 창구. 실제 값은 MaterialTable 에셋(Assets/Data/MaterialTable.asset) 한곳에 있다.
/// 단계(tier) = 표의 인덱스 (0 = 1등급 나무).
/// </summary>
public static class PieceTiers
{
    /// <summary>모든 블록은 등급과 관계없이 1m × 1m.</summary>
    public const float BlockSize = 1f;
    public const float HalfSize = BlockSize * 0.5f;

    static MaterialTable table;

    /// <summary>GameManager가 Awake에서 지정한다.</summary>
    public static void Use(MaterialTable materialTable) => table = materialTable;

    public static int Count => table.materials.Length;
    public static int MaxTier => Count - 1;
    public static int DroppableCount => Mathf.Clamp(table.droppableCount, 1, Count);

    public static MaterialData Get(int tier) => table.materials[tier];

    /// <summary>tier가 머지되면 만들어지는 단계. 최종 등급이면 -1.</summary>
    public static int MergeResultOf(int tier)
    {
        var result = Get(tier).mergeResult;
        return result == null ? -1 : table.IndexOf(result);
    }

    /// <summary>
    /// 외형을 SpriteRenderer에 입힌다 (#42).
    /// 자재 이미지가 있으면 1m × 1m에 꽉 차게 늘려 원래 색 그대로 그린다.
    /// 없으면 기존 흰 블록 스프라이트를 자재 색으로 칠한다.
    /// </summary>
    public static void ApplyLook(SpriteRenderer sr, int tier)
    {
        var data = Get(tier);
        if (data.sprite != null)
        {
            // Sliced로 바꾸면 Unity가 Transform 스케일을 이미지 비율로 바꾼다 (콜라이더도 같이 줄어듦). 스케일은 그대로 되돌린다.
            var scale = sr.transform.localScale;
            sr.sprite = data.sprite;
            sr.drawMode = SpriteDrawMode.Sliced; // 1px 테두리만 있는 Sliced = 지정한 크기로 늘림
            sr.size = new Vector2(BlockSize, BlockSize);
            sr.transform.localScale = scale;
            sr.color = Color.white;
        }
        else
        {
            sr.color = data.color;
        }
    }
}
