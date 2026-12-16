using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 중앙 정렬 (#36, #38): 놓인 블록을 토대 중앙(x = FoundationCenterX) 쪽으로 가로로 미끄러뜨려, 같은 높이 블록끼리 틈 없이 맞닿게 한다.
/// 맞닿은 같은 자재 블록은 기존 규칙(MergeResolver)대로 머지된다.
///
/// 움직이는 블록: 받쳐진(토대까지 이어진) 블록 중 위에 얹힌 블록이 없고, 거의 똑바로 서 있으며, 위아래로 움직이지 않는 블록.
/// 떨어지는 중인 블록·대기 블록·위에 다른 블록을 얹은 블록은 움직이지 않는다.
/// 멈추는 곳: 중앙에 닿았을 때, 중앙 쪽 옆면에 다른 블록이 닿았을 때(밀지 않음),
/// 다른 블록 위에 놓인 블록은 받침 블록 가장자리에서 CenterPullOverhang까지만 걸쳐 나간다(무게중심은 받침 위, 떨어지지 않음).
///
/// 떨림 방지(#38): 목표와 CenterPullStartDistance 이상 어긋날 때만 움직이기 시작하고, CenterPullStopDistance 안에 들어오면 멈춘다.
/// 멈춘 블록은 작은 흔들림(받침 블록이 조금 밀리는 것 등)으로 다시 움직이지 않는다.
/// </summary>
public class CenterPull
{
    readonly PieceSpawner spawner;
    readonly WeightSystem weights;
    readonly RaycastHit2D[] hits = new RaycastHit2D[8];
    readonly HashSet<Piece> sliding = new HashSet<Piece>();

    public CenterPull(PieceSpawner pieceSpawner, WeightSystem weightSystem)
    {
        spawner = pieceSpawner;
        weights = weightSystem;
    }

    /// <summary>지금 미끄러지는 중인 블록인지 (테스트·디버그용).</summary>
    public bool IsSliding(Piece p) => sliding.Contains(p);

    /// <summary>하중 계산 직후(받침·얹힘 정보가 정해진 뒤) 물리 단계마다 호출한다.</summary>
    public void Tick(float dt)
    {
        sliding.RemoveWhere(p => p == null);

        foreach (var p in spawner.Pieces)
        {
            if (p == null) continue;
            if (!CanMove(p, out float target))
            {
                sliding.Remove(p);
                continue;
            }

            float dx = target - p.Body.position.x;
            float dist = Mathf.Abs(dx);
            bool wasSliding = sliding.Contains(p);
            if (wasSliding ? dist < GameConfig.CenterPullStopDistance : dist < GameConfig.CenterPullStartDistance)
            {
                sliding.Remove(p);
                continue;
            }

            float dir = Mathf.Sign(dx);
            if (IsBlockedBySide(p, dir))
            {
                sliding.Remove(p);
                continue;
            }

            sliding.Add(p);
            var v = p.Body.linearVelocity;
            v.x = dir * Mathf.Min(GameConfig.CenterPullSpeed, dist / dt); // 목표를 넘어가지 않게
            p.Body.linearVelocity = v;
        }
    }

    /// <summary>움직여도 되는 블록이면 true와 목표 x를 낸다.</summary>
    bool CanMove(Piece p, out float target)
    {
        target = GameConfig.FoundationCenterX;
        if (!p.IsReleased || p.IsMerging || !p.IsSupported) return false;
        if (p.Load > GameConfig.LoadEpsilon) return false;                                   // 위에 얹힌 블록이 있음
        if (Mathf.Abs(p.Body.linearVelocity.y) > GameConfig.CenterPullMaxFallSpeed) return false; // 떨어지거나 튕기는 중
        if (!IsUpright(p)) return false;                                                     // 기울어진 블록
        if (weights.IsOnFoundation(p)) return true;

        // 다른 블록 위: 받침 블록 가장자리에서 CenterPullOverhang까지만 걸쳐 나간다.
        var supporters = weights.SupportersOf(p);
        if (supporters.Count == 0) return false;
        float lo = float.MaxValue, hi = float.MinValue;
        foreach (var s in supporters)
        {
            if (s == null) return false;
            if (Mathf.Abs(s.Body.linearVelocity.x) > GameConfig.CenterPullMaxSupportSpeed) return false; // 받침이 움직이는 중
            lo = Mathf.Min(lo, s.Body.position.x);
            hi = Mathf.Max(hi, s.Body.position.x);
        }
        float reach = PieceTiers.HalfSize - GameConfig.CenterPullEdgeMargin;
        target = Mathf.Clamp(target, lo - reach, hi + reach);
        return true;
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
