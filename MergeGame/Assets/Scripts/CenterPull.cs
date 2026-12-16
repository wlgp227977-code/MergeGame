using UnityEngine;

/// <summary>
/// 중앙 정렬 (#36): 놓인 블록을 토대 중앙(x = FoundationCenterX) 쪽으로 가로로 미끄러뜨려, 같은 높이 블록끼리 틈 없이 맞닿게 한다.
/// 맞닿은 같은 자재 블록은 기존 규칙(MergeResolver)대로 머지된다.
///
/// 움직이는 블록: 받쳐진(토대까지 이어진) 블록 중 위에 얹힌 블록이 없고, 거의 똑바로 서 있으며, 위아래로 움직이지 않는 블록.
/// 떨어지는 중인 블록·대기 블록·위에 다른 블록을 얹은 블록은 움직이지 않는다.
/// 멈추는 곳: 중앙에 닿았을 때, 중앙 쪽 옆면에 다른 블록이 닿았을 때(밀지 않음),
/// 다른 블록 위에 놓인 블록은 중심이 받쳐 주는 블록 위를 벗어나지 않는 곳까지만 (위층 블록이 미끄러져 떨어지지 않게).
/// </summary>
public class CenterPull
{
    readonly PieceSpawner spawner;
    readonly WeightSystem weights;
    readonly RaycastHit2D[] hits = new RaycastHit2D[8];

    public CenterPull(PieceSpawner pieceSpawner, WeightSystem weightSystem)
    {
        spawner = pieceSpawner;
        weights = weightSystem;
    }

    /// <summary>하중 계산 직후(받침·얹힘 정보가 정해진 뒤) 물리 단계마다 호출한다.</summary>
    public void Tick(float dt)
    {
        foreach (var p in spawner.Pieces)
        {
            if (p == null || !p.IsReleased || p.IsMerging || !p.IsSupported) continue;
            if (p.Load > GameConfig.LoadEpsilon) continue;                                  // 위에 얹힌 블록이 있음
            if (Mathf.Abs(p.Body.linearVelocity.y) > GameConfig.CenterPullMaxFallSpeed) continue; // 떨어지거나 튕기는 중
            if (!IsUpright(p)) continue;                                                    // 기울어진 블록

            float x = p.Body.position.x;
            float target = GameConfig.FoundationCenterX;
            if (!weights.IsOnFoundation(p))
            {
                // 다른 블록 위: 중심이 받쳐 주는 블록들의 중심 범위 안에 머물도록
                var supporters = weights.SupportersOf(p);
                if (supporters.Count == 0) continue;
                float lo = float.MaxValue, hi = float.MinValue;
                foreach (var s in supporters)
                {
                    lo = Mathf.Min(lo, s.Body.position.x);
                    hi = Mathf.Max(hi, s.Body.position.x);
                }
                target = Mathf.Clamp(target, lo, hi);
            }

            float dx = target - x;
            if (Mathf.Abs(dx) < GameConfig.CenterPullStopDistance) continue;

            float dir = Mathf.Sign(dx);
            if (IsBlockedBySide(p, dir)) continue;

            var v = p.Body.linearVelocity;
            v.x = dir * Mathf.Min(GameConfig.CenterPullSpeed, Mathf.Abs(dx) / dt); // 목표를 넘어가지 않게
            p.Body.linearVelocity = v;
        }
    }

    static bool IsUpright(Piece p)
    {
        float a = Mathf.Repeat(p.Body.rotation, 90f);
        return Mathf.Min(a, 90f - a) <= GameConfig.MergeMaxAngle;
    }

    /// <summary>dir 쪽 옆면에 다른 블록이 닿아 있거나 바로 앞에 있으면 true (아래 블록·토대는 제외).</summary>
    bool IsBlockedBySide(Piece p, float dir)
    {
        int n = p.Collider.Cast(new Vector2(dir, 0f), hits, GameConfig.CenterPullProbe, true);
        for (int i = 0; i < n; i++)
        {
            var h = hits[i];
            if (Mathf.Abs(h.normal.x) < 0.7f) continue; // 아래·위 접촉
            if (h.collider.TryGetComponent(out Piece other) && other != p) return true;
        }
        return false;
    }
}
