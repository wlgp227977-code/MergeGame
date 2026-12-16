using UnityEngine;

/// <summary>
/// 머지 판정 규칙 (docs/game-design.md 4장, 2D 정리는 #11, 모서리 접촉 #40):
/// 어떤 두 블록이 합쳐지는지, 합치면 몇 등급이 되는지, 결과물을 어디에 만드는지.
/// </summary>
public static class MergeRules
{
    /// <summary>같은 등급이고, 머지 결과 자재가 있으며(최종 등급 특수 합금 제외), 둘 다 놓였고 이미 머지 중이 아니면 합칠 수 있다.</summary>
    public static bool CanMerge(Piece a, Piece b)
    {
        if (a == null || b == null || a == b) return false;
        if (!a.IsReleased || !b.IsReleased) return false;
        if (a.IsMerging || b.IsMerging) return false;
        return a.Tier == b.Tier && PieceTiers.MergeResultOf(a.Tier) >= 0;
    }

    /// <summary>
    /// 맞닿음 (#40): 두 블록이 면·모서리·기울어진 채 어디로든 MergeTouchGap 이내로 닿아 있다.
    /// 블록 콜라이더 사이 최단 거리로 판정한다 (겹쳐 있으면 음수).
    /// </summary>
    public static bool AreTouching(Piece a, Piece b)
    {
        // 중심 거리가 대각선 길이 + 틈보다 멀면 닿을 수 없다 (빠른 제외)
        float reach = PieceTiers.BlockSize * 1.4143f + GameConfig.MergeTouchGap;
        if ((b.Body.position - a.Body.position).sqrMagnitude > reach * reach) return false;
        var d = a.Collider.Distance(b.Collider);
        return d.isValid && d.distance <= GameConfig.MergeTouchGap;
    }

    /// <summary>같은 등급 2개가 합쳐져 만들어지는 등급.</summary>
    public static int ResultTier(int tier) => PieceTiers.MergeResultOf(tier);

    /// <summary>
    /// 결과물을 만들 위치의 블록을 고른다.
    /// 1순위 Y가 낮은 블록, 2순위 토대 중앙과 수평거리 |x − centerX|가 짧은 블록, 3순위 고유 ID가 낮은 블록.
    /// </summary>
    public static Piece ChooseResultSite(Piece a, Piece b)
    {
        float eps = GameConfig.MergeTieEpsilon;

        float ya = a.Body.position.y, yb = b.Body.position.y;
        if (Mathf.Abs(ya - yb) > eps) return ya < yb ? a : b;

        float da = Mathf.Abs(a.Body.position.x - GameConfig.FoundationCenterX);
        float db = Mathf.Abs(b.Body.position.x - GameConfig.FoundationCenterX);
        if (Mathf.Abs(da - db) > eps) return da < db ? a : b;

        return a.Id < b.Id ? a : b;
    }
}
