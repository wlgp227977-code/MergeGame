/// <summary>머지 판정 규칙: 어떤 두 조각이 합쳐지는지, 합치면 몇 단계가 되는지.</summary>
public static class MergeRules
{
    // [변형 자리] 면 인접(상하좌우, 대각선 제외)과 최종 등급(특수 합금) 머지 불가(docs/game-design.md 3·4장)는 여기에서만 판정한다.

    /// <summary>같은 단계이고, 머지 결과 자재가 있으며(최종 등급 특수 합금 제외), 둘 다 이미 머지 중이 아니면 합칠 수 있다.</summary>
    public static bool CanMerge(Piece a, Piece b)
    {
        if (a == null || b == null) return false;
        if (a.IsMerging || b.IsMerging) return false;
        return a.Tier == b.Tier && PieceTiers.MergeResultOf(a.Tier) >= 0;
    }

    /// <summary>tier 두 개가 합쳐져 만들어지는 단계.</summary>
    public static int ResultTier(int tier) => PieceTiers.MergeResultOf(tier);
}
