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

    /// <summary>외형을 SpriteRenderer에 입힌다. 스프라이트가 지정되지 않았으면 기존 스프라이트를 유지한다.</summary>
    public static void ApplyLook(SpriteRenderer sr, int tier)
    {
        var data = Get(tier);
        if (data.sprite != null) sr.sprite = data.sprite;
        sr.color = data.color;
    }
}
