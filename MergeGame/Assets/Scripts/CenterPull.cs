using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 옆 블록에 붙이기 (#36, #38): 새로 놓인 블록을 같은 층의 가장 가까운 블록 쪽으로 가로로 빠르게(5 m/s) 미끄러뜨려 틈 없이 맞닿게 한다.
/// 맞닿은 같은 자재 블록은 기존 규칙(MergeResolver)대로 머지된다.
///
/// - 층에 혼자 있는 블록은 놓인 자리에 그대로 둔다 (중앙으로 끌지 않음).
/// - 이미 자리 잡은 블록은 움직이지 않는다. 새로 놓인 블록이 그 옆으로 와서 붙는다 (밀어내지 않음).
/// - 같은 층: 중심 높이 차이가 반 칸(HalfSize) 미만인 받쳐진 블록.
///
/// 움직이는 블록: 받쳐진(토대까지 이어진) 블록 중 아직 자리 잡지 않았고, 위에 얹힌 블록이 없고,
/// 평평하게 놓여(3° 이내) 흔들리지 않으며, 위아래로 움직이지 않는 블록.
/// 다른 블록 위에 놓인 블록은 받침 블록 중심에서 (반폭 - CenterPullEdgeMargin)까지만 걸쳐 나간다(무게중심은 받침 위, 떨어지지 않음).
///
/// 자리 잡기(#38): 옆 블록에 닿았거나, 혼자이거나, 더 갈 수 없으면 가로로 멈춘 뒤 자리 잡은 것으로 기록한다.
/// 자리 잡은 블록은 떨어지거나(위아래로 빠르게 움직임) 받쳐 주던 블록이 없어지기 전까지 다시 미끄러지지 않는다.
/// 위층 블록이 미끄러지면 마찰로 아래 기둥이 살짝 흔들리고, 그 흔들림으로 다시 미끄러지는 되먹임을 이것으로 끊는다.
/// </summary>
public class CenterPull
{
    readonly PieceSpawner spawner;
    readonly WeightSystem weights;
    readonly RaycastHit2D[] hits = new RaycastHit2D[8];
    readonly HashSet<Piece> sliding = new HashSet<Piece>();
    readonly Dictionary<Piece, Piece[]> settledOn = new Dictionary<Piece, Piece[]>(); // 자리 잡은 블록 → 그때 받쳐 주던 블록들
    readonly List<Piece> gone = new List<Piece>();

    public CenterPull(PieceSpawner pieceSpawner, WeightSystem weightSystem)
    {
        spawner = pieceSpawner;
        weights = weightSystem;
    }

    /// <summary>지금 미끄러지는 중인 블록인지 (테스트·디버그용).</summary>
    public bool IsSliding(Piece p) => sliding.Contains(p);

    /// <summary>자리 잡은 블록인지 (테스트·디버그용).</summary>
    public bool IsSettled(Piece p) => settledOn.ContainsKey(p);

    /// <summary>하중 계산 직후(받침·얹힘 정보가 정해진 뒤) 물리 단계마다 호출한다.</summary>
    public void Tick(float dt)
    {
        sliding.RemoveWhere(p => p == null);
        gone.Clear();
        foreach (var p in settledOn.Keys) if (p == null) gone.Add(p);
        foreach (var p in gone) settledOn.Remove(p);

        foreach (var p in spawner.Pieces)
        {
            if (p == null || !p.IsReleased || p.IsMerging) continue;
            if (Mathf.Abs(p.Body.linearVelocity.y) > GameConfig.CenterPullMaxFallSpeed)
            {
                // 떨어지거나 튕기는 중: 내려앉으면 다시 자리 잡는다
                sliding.Remove(p);
                settledOn.Remove(p);
                continue;
            }

            bool wasSliding = sliding.Contains(p);
            if (!wasSliding && IsStillSettled(p)) continue; // 이미 자리 잡음: 움직이지 않는다

            if (!CanMove(p, out float lo, out float hi))
            {
                // 움직일 수 없는 블록(위에 블록이 얹힘 등)은 그 자리에 자리 잡는다
                if (wasSliding) StopSliding(p);
                if (p.IsSupported) TrySettle(p);
                continue;
            }

            var neighbor = NearestInRow(p);
            if (neighbor == null)
            {
                // 이 층에 혼자: 놓인 자리 그대로
                if (wasSliding) StopSliding(p);
                TrySettle(p);
                continue;
            }

            float x = p.Body.position.x;
            float dir = Mathf.Sign(neighbor.Body.position.x - x);
            float target = Mathf.Clamp(neighbor.Body.position.x - dir * PieceTiers.BlockSize, lo, hi); // 옆 블록에 맞닿는 자리 (걸칠 수 있는 범위 안)
            float dist = (target - x) * dir; // 옆 블록 쪽으로 가야 할 거리

            float step = GameConfig.CenterPullSpeed * dt;
            float gap = SideGap(p, dir, step + GameConfig.CenterPullProbe);
            if (gap <= GameConfig.CenterPullTouchGap || dist < GameConfig.CenterPullStopDistance)
            {
                // 옆 블록에 닿았거나 더 갈 수 없음: 멈추고 자리 잡는다 (옆 블록을 밀지 않는다)
                if (wasSliding) StopSliding(p);
                TrySettle(p);
                continue;
            }

            // 이번 단계에 갈 거리: 목표까지, 옆 블록까지(딱 맞닿도록) 중 가까운 쪽, 최대 CenterPullSpeed
            float move = Mathf.Min(step, dist, gap - GameConfig.CenterPullTouchGap * 0.5f);
            sliding.Add(p);
            var v = p.Body.linearVelocity;
            v.x = dir * move / dt;
            p.Body.linearVelocity = v;
        }
    }

    /// <summary>같은 층(중심 높이 차이가 반 칸 미만)에서 가로로 가장 가까운 받쳐진 블록. 없으면 null.</summary>
    Piece NearestInRow(Piece p)
    {
        Piece best = null;
        float bestDx = float.MaxValue;
        var pos = p.Body.position;
        foreach (var q in spawner.Pieces)
        {
            if (q == null || q == p || !q.IsReleased || q.IsMerging || !q.IsSupported) continue;
            if (Mathf.Abs(q.Body.position.y - pos.y) >= PieceTiers.HalfSize) continue;
            float dx = Mathf.Abs(q.Body.position.x - pos.x);
            if (dx < bestDx)
            {
                bestDx = dx;
                best = q;
            }
        }
        return best;
    }

    /// <summary>가로로 멈춰 있으면 자리 잡은 것으로 기록한다. 아직 움직이는 중(머지 결과의 남은 속도 등)이면 다음 단계에 다시 본다.</summary>
    void TrySettle(Piece p)
    {
        if (Mathf.Abs(p.Body.linearVelocity.x) >= GameConfig.CenterPullRestSpeed) return;
        settledOn[p] = new List<Piece>(weights.SupportersOf(p)).ToArray();
    }

    /// <summary>미끄러지기를 멈추고 가로 속도를 없앤다 (지나쳐 떨어지거나 옆 블록을 밀지 않게).</summary>
    void StopSliding(Piece p)
    {
        sliding.Remove(p);
        var v = p.Body.linearVelocity;
        v.x = 0f;
        p.Body.linearVelocity = v;
    }

    /// <summary>움직여도 되는 블록이면 true와 갈 수 있는 x 범위를 낸다.</summary>
    bool CanMove(Piece p, out float lo, out float hi)
    {
        lo = float.NegativeInfinity;
        hi = float.PositiveInfinity;
        if (!p.IsSupported) return false;
        if (p.Load > GameConfig.LoadEpsilon) return false; // 위에 얹힌 블록이 있음
        if (!IsUpright(p)) return false;                   // 기울어졌거나 흔들리는 블록
        if (weights.IsOnFoundation(p)) return true;

        // 다른 블록 위: 받침 블록 중심에서 (반폭 - CenterPullEdgeMargin)까지만 걸쳐 나간다.
        var supporters = weights.SupportersOf(p);
        if (supporters.Count == 0) return false;
        lo = float.MaxValue;
        hi = float.MinValue;
        foreach (var s in supporters)
        {
            if (s == null) return false;
            if (Mathf.Abs(s.Body.linearVelocity.x) > GameConfig.CenterPullMaxSupportSpeed) return false; // 받침이 움직이는 중
            lo = Mathf.Min(lo, s.Body.position.x);
            hi = Mathf.Max(hi, s.Body.position.x);
        }
        float reach = PieceTiers.HalfSize - GameConfig.CenterPullEdgeMargin;
        lo -= reach;
        hi += reach;
        return true;
    }

    /// <summary>자리 잡은 뒤 받쳐 주던 블록이 모두 그대로 있으면 true (머지·파괴로 없어지면 다시 자리 잡는다).</summary>
    bool IsStillSettled(Piece p)
    {
        if (!settledOn.TryGetValue(p, out var supporters)) return false;
        foreach (var s in supporters)
            if (s == null || s.IsMerging) { settledOn.Remove(p); return false; }
        return true;
    }

    static bool IsUpright(Piece p)
    {
        float a = Mathf.Repeat(p.Body.rotation, 90f);
        // 모서리로 기대 있거나 흔들리는 블록은 끌지 않는다 (끌면 흔들림이 계속됨)
        return Mathf.Min(a, 90f - a) <= GameConfig.CenterPullMaxAngle && Mathf.Abs(p.Body.angularVelocity) <= GameConfig.CenterPullMaxSpinSpeed;
    }

    /// <summary>dir 쪽으로 maxDistance 안에 있는 가장 가까운 옆 블록까지의 거리 (없으면 무한대). 아래 블록·토대는 제외.</summary>
    float SideGap(Piece p, float dir, float maxDistance)
    {
        float gap = float.PositiveInfinity;
        int n = p.Collider.Cast(new Vector2(dir, 0f), hits, maxDistance, true);
        for (int i = 0; i < n; i++)
        {
            var h = hits[i];
            if (Mathf.Abs(h.normal.x) < 0.7f) continue; // 아래·위 접촉
            if (h.collider.TryGetComponent(out Piece other) && other != p) gap = Mathf.Min(gap, h.distance);
        }
        return gap;
    }
}
