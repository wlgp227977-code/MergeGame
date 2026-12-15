using UnityEngine;

/// <summary>
/// 머지 판정 규칙 (docs/game-design.md 4장, 2D 정리는 #11):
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
    /// 면 인접: b가 a의 위/아래/왼쪽/오른쪽 면에 맞닿아 있다.
    /// 두 블록 방향이 거의 같고(MergeMaxAngle 이내), 맞닿은 면 사이 틈이 MergeFaceGap 이하이며,
    /// 면이 MergeMinFaceOverlap 이상 겹쳐야 한다. 모서리(대각선)로만 닿은 경우는 겹침이 없어 제외된다.
    /// </summary>
    public static bool AreFaceAdjacent(Piece a, Piece b)
    {
        float angle = Mathf.Abs(Mathf.DeltaAngle(a.Body.rotation, b.Body.rotation)) % 90f;
        if (Mathf.Min(angle, 90f - angle) > GameConfig.MergeMaxAngle) return false;

        // a의 로컬 축 기준 b의 상대 위치
        Vector2 local = Quaternion.Euler(0f, 0f, -a.Body.rotation) * (b.Body.position - a.Body.position);
        float ax = Mathf.Abs(local.x), ay = Mathf.Abs(local.y);
        float size = PieceTiers.BlockSize;

        // 좌우 면: 가로 거리 ≈ 1, 세로로 충분히 겹침 / 상하 면: 세로 거리 ≈ 1, 가로로 충분히 겹침
        bool side = ax >= size - GameConfig.MergeFaceGap * 2f && ax <= size + GameConfig.MergeFaceGap && size - ay >= GameConfig.MergeMinFaceOverlap;
        bool vertical = ay >= size - GameConfig.MergeFaceGap * 2f && ay <= size + GameConfig.MergeFaceGap && size - ax >= GameConfig.MergeMinFaceOverlap;
        return side || vertical;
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
