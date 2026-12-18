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
/// 움직이는 블록: 받쳐진(토대까지 이어진) 블록 중 아직 자리 잡지 않았고,
/// 평평하게 놓여(3° 이내) 흔들리지 않으며, 위아래로 움직이지 않는 블록.
/// 위에 블록이 얹혀 있어도 미끄러진다(#46). 얹힌 블록들(그 위의 블록까지)은 같은 속도로 함께 옮겨, 블록끼리 마찰로 끌리거나 흔들리지 않게 한다.
/// 얹힌 블록이 아직 내려앉는(튕기는·흔들리는) 중이면 자리 잡지 않고 기다린다.
/// 얹힌 블록이 다른 블록에도 걸쳐 있으면 그 블록은 제자리에 붙잡고 아래 블록만 미끄러진다(#64). 붙잡은 블록이 떨어질 수 있으면 기다린다.
/// 옆 블록에 닿았는지는 함께 움직이는 블록 전부로 살핀다(위층 블록이 옆 블록을 밀지 않게).
/// 다른 블록 위에 놓인 블록은 받침 블록 중심에서 (반폭 - CenterPullEdgeMargin)까지만 걸쳐 나간다(무게중심은 받침 위, 떨어지지 않음).
/// 받침 범위는 받침 블록과 아래 줄에서 맞닿아 이어진 블록들 전체다(#58: 1 mm 미만 높이 차로 접촉이 빠져도 이어진 바닥 위를 미끄러짐).
///
/// 자리 잡기(#38): 옆 블록에 닿았거나, 혼자이거나, 더 갈 수 없으면 가로로 멈춘 뒤 자리 잡은 것으로 기록한다.
/// 기울어졌거나 흔들리거나 받침이 움직이는 중이라 지금 움직일 수 없는 블록은 자리 잡지 않고 기다린다(#52: 내려앉는 순간의 흔들림에 자리 잡으면 틈이 남음).
/// 걸칠 수 있는 범위 끝에 막혀 옆 블록에 못 닿은 블록도 자리 잡지 않고 기다린다(#54: 받침이 덜 잡힌 순간의 좁은 범위로 자리 잡으면 틈이 남음).
/// 자리 잡은 블록은 떨어지거나(자리 잡은 높이에서 CenterPullSettleDrop 넘게 벗어남), 받쳐 주던 블록이 없어지거나 기울기 전까지 다시 미끄러지지 않는다.
/// 위층 블록이 미끄러지면 마찰로 아래 기둥이 살짝 흔들리고, 그 흔들림으로 다시 미끄러지는 되먹임을 이것으로 끊는다.
/// 착지 충격으로 튕기기만 해서는(높이가 그대로) 자리 잡음을 풀지 않는다(#81, #84).
///
/// 자리 고정(#81, #84, #100): 자리 잡은 블록은 가로 위치와 회전을 물리에서 고정한다(Rigidbody2D.constraints). 위아래로는 그대로 떨어질 수 있다.
/// 마찰이 낮고(0.2) 자재 무게 차이가 커서, 고정하지 않으면 착지 충격이 쌓여 높은 기둥이 휘청이고 가운데 블록이 옆으로 빠져나온다.
/// 블록이 이음매에 비스듬히 떨어지며 쐐기처럼 아래 블록을 벌리거나, 착지 충격에 아래 블록이 밀리지도 않는다.
/// 아래 블록과 함께 옮겨질 때(ApplyCarries)만 그 단계 동안 고정을 푼다. 자리 잡음이 풀리면 고정도 푼다.
/// 균형(#103): 블록마다 자기와 그 위에 쌓인 블록 전체의 무게중심을 구한다. 받침 윗면(토대 위면 토대) 밖이면
/// 그 블록과 위의 블록 전부의 고정을 풀고 자리 잡지 않는다. 계단처럼 기운 탑이 고정된 채 버티지 않고 물리로 넘어간다.
/// 층에 혼자인 블록도 착지 충격으로 생긴 가로 속도를 없애고 그 자리에 자리 잡는다(놓인 자리 그대로).
///
/// 혼자 자리 잡은 블록(#83): 나중에 같은 층에 자리 잡은 블록이 생겼는데 맞닿아 있지 않으면 자리 잡음을 풀고 그 쪽으로 미끄러진다.
/// 무너진 뒤 먼저 내려앉은 블록이 혼자로 자리 잡아, 나중에 내려앉은 블록들과 틈을 둔 채 남지 않게 한다.
/// 이웃이 아직 자리 잡지 않았으면(미끄러져 오는 중) 그대로 기다린다(새 블록이 붙으러 온다).
/// 이어진 바닥이 없어 그 이웃에 닿을 수 없으면(떨어진 다른 기둥 위 등) 자리 잡음을 풀지 않는다(#107).
/// 먼저 놓인 블록은 나중 블록을 따라가지 않는다(#109): 처음 자리 잡은(무너져 다시 내려앉은 게 아닌) 블록은
/// 이웃이 자기보다 먼저 자리 잡았을 때만 다시 붙는다. 위에 블록이 얹혀 있으면 다시 붙지 않는다(기둥째 미끄러지지 않게).
/// 한 번 자리 잡았던 블록이 위에 블록을 얹은 채 자리 잡음이 풀리면, 옆으로 미끄러지지 않고 그 자리에 다시 자리 잡는다(#109).
///
/// 머지(#117): 머지 결과는 새 블록으로 만들어지므로, 결과 자리 블록의 자리 잡음 기록을 그대로 이어받는다.
/// 이어받지 않으면 아래 깔린 블록이 머지되는 순간 처음 놓인 블록처럼 옆으로 미끄러지며 위에 쌓인 블록까지 함께 옮긴다.
/// 결과 자리 블록 위에 자리 잡았던 블록들도 받침이 결과 블록으로 바뀐 것으로 보아 자리 잡음을 유지한다.
///
/// 빈자리 메우기(#175): 머지로 지워진 블록(결과 자리가 아닌 쪽)의 자리가 비면, 그 옆에 같은 층으로 이어져 자리 잡은 블록들을
/// 빈자리 쪽으로 다시 미끄러뜨린다(위에 얹힌 블록째, #46). 자리 잡은 순서(#109)·얹힌 블록(#109) 제한은 이때 보지 않는다.
/// 빈자리 쪽으로 가장 가까운 블록에 맞닿으면 다시 자리 잡는다. 그 쪽에 블록이 없거나 갈 수 없으면 그 자리에 다시 자리 잡는다.
/// 줄줄이 이어진 블록은 앞 블록이 움직여 틈이 생기길 기다렸다가 따라간다. CenterPullRejoinTimeout 안에 끝나지 않으면 평소대로 돌아간다.
///
/// 떨어지는 중의 머지(#195): 깨진 블록 위에서 떨어지던 블록이 머지되면, 지워진 블록 자리는 공중이라 빈자리 메우기를 하지 않고,
/// 떨어지는 결과 자리 블록의 자리 잡음도 이어받지 않는다(공중에서 고정되지 않게). 내려앉은 뒤 평소대로 자리 잡는다.
/// </summary>
public class CenterPull
{
    readonly PieceSpawner spawner;
    readonly WeightSystem weights;
    readonly RaycastHit2D[] hits = new RaycastHit2D[8];
    readonly HashSet<Piece> sliding = new HashSet<Piece>();
    readonly Dictionary<Piece, Piece[]> settledOn = new Dictionary<Piece, Piece[]>(); // 자리 잡은 블록 → 그때 받쳐 주던 블록들
    readonly Dictionary<Piece, float> settledY = new Dictionary<Piece, float>();      // 자리 잡은 블록 → 그때 중심 높이
    readonly HashSet<Piece> settledAlone = new HashSet<Piece>();                      // 층에 혼자여서 자리 잡은 블록 (#83)
    readonly Dictionary<Piece, int> settleOrder = new Dictionary<Piece, int>();       // 자리 잡은 순서 (#109: 먼저 놓인 블록이 나중 블록을 따라가지 않게)
    readonly HashSet<Piece> everSettled = new HashSet<Piece>();                       // 한 번이라도 자리 잡았던 블록 (#109)
    readonly HashSet<Piece> resettled = new HashSet<Piece>();                         // 자리 잡음이 풀렸다가 다시 자리 잡은 블록 (무너진 뒤 등, #109)
    int settleCount;
    readonly List<Piece> gone = new List<Piece>();
    readonly Dictionary<Piece, List<Piece>> riders = new Dictionary<Piece, List<Piece>>(); // 블록 → 바로 위에 얹힌 블록들 (이번 단계)
    readonly List<Piece> stack = new List<Piece>();       // 함께 움직일 블록 (맨 앞이 미끄러지는 블록)
    readonly HashSet<Piece> stackSet = new HashSet<Piece>();
    readonly List<Piece> pinned = new List<Piece>();      // 묶음 위에 얹혔지만 묶음 밖 블록에도 걸쳐 있어 제자리에 붙잡을 블록 (#64)
    readonly List<(Piece piece, float vx)> carries = new List<(Piece, float)>(); // 이번 단계에 얹힌 블록에 그대로 줄 가로 속도
    readonly List<Piece> byHeight = new List<Piece>();                              // 균형 계산용: 높은 블록부터
    readonly Dictionary<Piece, float> loadMass = new Dictionary<Piece, float>();    // 블록 + 위에 쌓인 블록의 질량 (걸친 블록은 받침 수로 나눔)
    readonly Dictionary<Piece, float> loadMoment = new Dictionary<Piece, float>();  // 위 질량 × x 의 합
    readonly HashSet<Piece> unbalanced = new HashSet<Piece>();                      // 무게중심이 받침 밖이라 넘어가야 할 블록과 그 위 블록 전부 (#103)
    readonly Dictionary<Piece, (float dir, float time)> refill = new Dictionary<Piece, (float, float)>(); // 머지로 빈자리 쪽으로 다시 붙을 블록 → (방향, 남은 시간) (#175)
    readonly List<Piece> refillKeys = new List<Piece>();

    public CenterPull(PieceSpawner pieceSpawner, WeightSystem weightSystem)
    {
        spawner = pieceSpawner;
        weights = weightSystem;
    }

    /// <summary>지금 미끄러지는 중인 블록인지 (테스트·디버그용).</summary>
    public bool IsSliding(Piece p) => sliding.Contains(p);

    /// <summary>자리 잡은 블록인지 (테스트·디버그용).</summary>
    public bool IsSettled(Piece p) => settledOn.ContainsKey(p);

    /// <summary>
    /// 머지 직후 (MergeResolver.Replaced): 결과 블록이 결과 자리 블록(site)의 자리 잡음 기록을 이어받는다 (#117).
    /// 다른 블록의 받침 기록에서 site를 결과 블록으로 바꾼다. 함께 지워진 블록(other)을 받침으로 둔 블록은
    /// 다음 단계에 받침이 사라진 것으로 보아 자리 잡음이 풀린다(그 자리는 비었으므로).
    /// </summary>
    public void OnMerged(Piece site, Piece other, Piece merged)
    {
        // 떨어지는 중에 머지된 블록(#195)의 자리는 층의 빈자리가 아니다(공중). 옆 기둥 블록을 그 쪽으로 끌지 않는다.
        if (IsResting(other)) MarkRefill(site, other, merged);

        foreach (var sup in settledOn.Values)
            for (int i = 0; i < sup.Length; i++)
                if (sup[i] == site) sup[i] = merged;

        if (settleOrder.TryGetValue(site, out int order)) settleOrder[merged] = order;
        if (everSettled.Contains(site)) everSettled.Add(merged);
        if (resettled.Contains(site)) resettled.Add(merged);
        if (!settledOn.TryGetValue(site, out var supporters)) return;
        // 결과 자리 블록이 떨어지는 중이면(자리 잡음 기록이 아직 안 풀렸을 뿐) 이어받지 않는다(#195).
        // 이어받으면 결과 블록이 공중에서 가로 위치·회전이 고정된 채 떨어진다. 내려앉으면 평소대로 자리 잡는다.
        if (!IsResting(site)) return;

        var kept = new List<Piece>(supporters.Length);
        foreach (var s in supporters)
            if (s != other) kept.Add(s); // 위아래 머지에서 지워진 블록은 받침이 아니다
        settledOn[merged] = kept.ToArray();
        settledY[merged] = settledY[site];
        if (settledAlone.Contains(site)) settledAlone.Add(merged);
        Lock(merged);
    }

    /// <summary>
    /// 머지로 other 자리가 비었다 (#175). 그 양옆으로 같은 층에서 맞닿아 이어진 블록들을 빈자리 쪽으로 다시 붙을 블록으로 기록하고 자리 잡음을 푼다.
    /// 결과 블록(site 자리) 쪽은 그대로 이어져 있으므로 그 쪽으로는 따라가지 않는다.
    /// </summary>
    void MarkRefill(Piece site, Piece other, Piece merged)
    {
        Vector2 hole = other.Body.position;
        float join = PieceTiers.BlockSize + GameConfig.CenterPullRowJoinGap;
        for (int side = -1; side <= 1; side += 2)
        {
            float edge = hole.x;
            while (true)
            {
                Piece next = null;
                float best = float.MaxValue;
                foreach (var q in spawner.Pieces)
                {
                    if (q == null || q == other || !q.IsReleased) continue;
                    if (Mathf.Abs(q.Body.position.y - hole.y) >= PieceTiers.HalfSize) continue;
                    float dx = (q.Body.position.x - edge) * side;
                    if (dx <= 0f || dx > join || dx >= best) continue;
                    best = dx;
                    next = q;
                }
                // 결과 블록 쪽, 머지 중인 블록, 이어진 블록이 더 없으면 멈춘다
                if (next == null || next == site || next == merged || next.IsMerging || !next.IsSupported) break;
                if (settledOn.ContainsKey(next)) Unsettle(next);
                refill[next] = (-side, GameConfig.CenterPullRejoinTimeout);
                edge = next.Body.position.x;
            }
        }
    }

    /// <summary>빈자리 메우기 기록을 정리한다: 없어진 블록을 빼고, 남은 시간이 다 된 블록은 평소대로 돌린다 (#175).</summary>
    void TickRefill(float dt)
    {
        refillKeys.Clear();
        refillKeys.AddRange(refill.Keys);
        foreach (var p in refillKeys)
        {
            var (dir, time) = refill[p];
            time -= dt;
            if (p == null || time <= 0f) refill.Remove(p);
            else refill[p] = (dir, time);
        }
    }

    /// <summary>하중 계산 직후(받침·얹힘 정보가 정해진 뒤) 물리 단계마다 호출한다.</summary>
    public void Tick(float dt)
    {
        sliding.RemoveWhere(p => p == null);
        gone.Clear();
        foreach (var p in settledOn.Keys) if (p == null) gone.Add(p);
        foreach (var p in gone) Unsettle(p);
        settledAlone.RemoveWhere(p => p == null);
        everSettled.RemoveWhere(p => p == null);
        resettled.RemoveWhere(p => p == null);
        gone.Clear();
        foreach (var p in settleOrder.Keys) if (p == null) gone.Add(p);
        foreach (var p in gone) settleOrder.Remove(p);
        TickRefill(dt);
        BuildRiders();
        FindUnbalanced();
        carries.Clear();

        foreach (var p in spawner.Pieces)
        {
            if (p == null || !p.IsReleased || p.IsMerging) continue;

            if (unbalanced.Contains(p))
            {
                // 위에 쌓인 블록까지 합친 무게중심이 받침 밖: 고정을 풀고 자리 잡지 않아 물리로 넘어가게 둔다(#103)
                Unsettle(p);
                sliding.Remove(p);
                continue;
            }

            bool wasSliding = sliding.Contains(p);
            bool refilling = refill.TryGetValue(p, out var fill); // 머지로 빈자리 쪽으로 다시 붙는 중 (#175)
            if (!wasSliding && !refilling && IsStillSettled(p))
            {
                if (HasFallen(p) || HasUnsteadySupporter(p)) Unsettle(p); // 떨어졌거나 받침이 기욺: 물리에 맡긴다
                else if (HasGapToSettledNeighbor(p)) Unsettle(p); // 혼자 자리 잡았는데 떨어진 곳에 자리 잡은 이웃이 생김 (#83)
                else
                {
                    // 이미 자리 잡음: 움직이지 않는다. 가로 위치·회전을 고정한다(#81, #84, #100).
                    Lock(p);
                    continue;
                }
            }

            if (Mathf.Abs(p.Body.linearVelocity.y) > GameConfig.CenterPullMaxFallSpeed)
            {
                // 떨어지거나 튕기는 중: 내려앉으면 다시 자리 잡는다
                sliding.Remove(p);
                continue;
            }

            if (!CanMove(p, out float lo, out float hi))
            {
                // 지금은 움직일 수 없음(기울어짐·흔들림·받침이 움직이는 중 등): 자리 잡지 않고 기다린다.
                // 내려앉는 순간의 짧은 흔들림에 자리 잡으면 다시는 미끄러지지 않아 옆 블록과 틈이 남는다(#52).
                if (wasSliding) StopSliding(p);
                continue;
            }

            if (!refilling && everSettled.Contains(p) && HasRiders(p))
            {
                // 자리 잡았다가 풀린 블록이 위에 블록을 얹고 있음: 옆으로 미끄러지지 않고 그 자리에 다시 자리 잡는다(#109).
                // 나중에 놓인 블록 쪽으로 기둥째 미끄러지지 않게 한다.
                StopSliding(p);
                TrySettle(p);
                continue;
            }

            var neighbor = NearestInRow(p, refilling ? fill.dir : 0f);
            if (neighbor == null)
            {
                // 이 층에 혼자: 놓인 자리 그대로. 착지 충격으로 생긴 가로 속도도 없앤다(#81).
                StopSliding(p);
                // 빈자리 메우기인데 빈자리 쪽에 블록이 안 보임: 막 생긴 머지 결과는 첫 단계에 아직 받쳐지지 않은 것으로 나오므로
                // 바로 자리 잡지 않고 기다린다. CenterPullRejoinTimeout이 지나면 평소대로 돌아간다(#175).
                if (!refilling && TrySettle(p)) settledAlone.Add(p);
                continue;
            }

            float x = p.Body.position.x;
            float dir = Mathf.Sign(neighbor.Body.position.x - x);
            float touch = neighbor.Body.position.x - dir * PieceTiers.BlockSize; // 옆 블록에 맞닿는 자리
            float target = Mathf.Clamp(touch, lo, hi);                         // 걸칠 수 있는 범위 안
            float dist = (target - x) * dir; // 옆 블록 쪽으로 가야 할 거리
            // 빈자리 메우기에서 앞 블록도 빈자리 쪽으로 갈 차례면, 앞 블록이 움직여 틈이 생길 때까지 기다린다(#175)
            if (refilling && !wasSliding && refill.ContainsKey(neighbor) && dist < GameConfig.CenterPullStopDistance) continue;
            if (dist < GameConfig.CenterPullStopDistance)
            {
                if (wasSliding) StopSliding(p);
                // 걸칠 수 있는 범위 끝에서 멈춤: 자리 잡지 않고 기다린다.
                // 받침은 지금 닿은 블록으로 정해져, 내려앉거나 다음 받침 위로 넘어가는 순간엔 범위가 실제보다 좁다(#54).
                // 빈자리 메우기는 이어진 바닥 끝에 막히면 기다리지 않고 그 자리에 다시 자리 잡는다(#175: 자리 잡았던 블록을 풀어 둔 채 두지 않음).
                if (refilling) { SettleRefill(p); continue; }
                if ((touch - target) * dir > GameConfig.CenterPullStopDistance) continue;
                // 옆 블록에 맞닿는 자리에 왔음: 자리 잡는다
                TrySettle(p);
                continue;
            }

            if (!CollectStack(p, dir))
            {
                // 얹힌 블록이 아직 내려앉는 중이거나, 걸친 블록이 떨어질 수 있음: 자리 잡지 않고 기다린다
                if (wasSliding) StopSliding(p);
                continue;
            }

            float step = GameConfig.CenterPullSpeed * dt;
            float gap = StackSideGap(dir, step + GameConfig.CenterPullProbe);
            if (gap <= GameConfig.CenterPullTouchGap)
            {
                // 빈자리 메우기에서 앞 블록도 빈자리 쪽으로 갈 차례면, 앞 블록이 움직여 틈이 생길 때까지 기다린다(#175)
                if (refilling && !wasSliding && refill.ContainsKey(neighbor)) continue;
                // 옆 블록에 닿았거나 더 갈 수 없음: 멈추고 자리 잡는다 (옆 블록을 밀지 않는다)
                if (wasSliding) StopSliding(p);
                if (refilling) SettleRefill(p);
                else TrySettle(p);
                continue;
            }

            // 이번 단계에 갈 거리: 목표까지, 옆 블록까지(딱 맞닿도록) 중 가까운 쪽, 최대 CenterPullSpeed
            float move = Mathf.Min(step, dist, gap - GameConfig.CenterPullTouchGap * 0.5f);
            sliding.Add(p);
            var v = p.Body.linearVelocity;
            v.x = dir * move / dt;
            p.Body.linearVelocity = v;
            carries.Add((p, v.x));
        }

        ApplyCarries();
    }

    /// <summary>받침 정보로 블록마다 바로 위에 얹힌 블록 목록을 만든다.</summary>
    void BuildRiders()
    {
        gone.Clear();
        foreach (var kv in riders)
        {
            if (kv.Key == null) gone.Add(kv.Key);
            else kv.Value.Clear();
        }
        foreach (var p in gone) riders.Remove(p);

        foreach (var q in spawner.Pieces)
        {
            if (q == null || !q.IsReleased || q.IsMerging) continue;
            foreach (var s in weights.SupportersOf(q))
            {
                if (s == null) continue; // 받침 목록에는 같은 층 옆 블록이 끼지 않는다 (WeightSystem, #80)
                if (!riders.TryGetValue(s, out var list)) riders[s] = list = new List<Piece>();
                list.Add(q);
            }
        }
    }

    /// <summary>
    /// p와 그 위에 얹힌 블록 전부(위의 위까지)를 stack에 모은다.
    /// 얹힌 블록이 기울어졌거나 흔들리거나 위아래로 움직이는 중이면 false (곧 내려앉으니 기다림).
    /// 묶음 밖 블록에도 걸쳐 있는 블록(과 그 위 블록)은 묶음에서 빼고, 묶음 위에 직접 걸친 블록은 pinned에 모아 제자리에 붙잡는다(#64).
    /// 붙잡은 블록이 묶음이 빠져나간 뒤 떨어질 수 있으면 false (기다림). dir = 묶음이 갈 방향 (0이면 멈추는 중).
    /// </summary>
    bool CollectStack(Piece p, float dir)
    {
        stack.Clear();
        stackSet.Clear();
        pinned.Clear();
        stack.Add(p);
        stackSet.Add(p);
        for (int i = 0; i < stack.Count; i++)
        {
            if (!riders.TryGetValue(stack[i], out var list)) continue;
            foreach (var q in list)
                if (stackSet.Add(q)) stack.Add(q);
        }

        for (int i = 1; i < stack.Count; i++)
        {
            var q = stack[i];
            if (q.IsMerging || weights.IsOnFoundation(q) || unbalanced.Contains(q)) return false; // 넘어가는 중인 블록은 옮기지 않는다 (#103)
            if (!IsUpright(q) || Mathf.Abs(q.Body.linearVelocity.y) > GameConfig.CenterPullMaxFallSpeed) return false;
        }

        // 묶음 밖 블록에도 걸친 블록은 묶음에서 뺀다. 빠진 블록 위의 블록도 같은 이유로 다음 바퀴에 빠진다.
        bool removed = true;
        while (removed)
        {
            removed = false;
            for (int i = stack.Count - 1; i >= 1; i--)
            {
                var q = stack[i];
                foreach (var s in weights.SupportersOf(q))
                {
                    if (s != null && stackSet.Contains(s)) continue;
                    // 빈자리 메우기(#175): 다른 받침도 같은 쪽으로 뒤따라 오면 함께 옮긴다(받침이 줄줄이 따라오므로 떨어지지 않음)
                    if (s != null && FollowsRefill(p, s)) continue;
                    stack.RemoveAt(i);
                    stackSet.Remove(q);
                    removed = true;
                    break;
                }
            }
        }

        // 묶음 위에 직접 걸친 블록: 제자리에 붙잡는다. 떨어질 수 있으면 기다린다.
        foreach (var m in stack)
        {
            if (!riders.TryGetValue(m, out var list)) continue;
            foreach (var q in list)
            {
                if (stackSet.Contains(q) || pinned.Contains(q)) continue;
                if (!SafeToPin(q, m, dir)) return false;
                pinned.Add(q);
            }
        }
        return true;
    }

    /// <summary>
    /// 걸친 블록 q 아래에서 묶음 블록 m이 dir 쪽으로 빠져나가도 q가 떨어지지 않으면 true.
    /// m이 q의 다른 받침 쪽으로 가거나(받침 면이 줄지 않음), q 중심이 다른 받침만으로 걸칠 수 있는 범위 안이면 안전하다.
    /// </summary>
    bool SafeToPin(Piece q, Piece m, float dir)
    {
        if (dir == 0f) return true;
        float lo = float.MaxValue, hi = float.MinValue;
        bool toward = true;
        foreach (var s in weights.SupportersOf(q))
        {
            if (s == null || stackSet.Contains(s)) continue;
            lo = Mathf.Min(lo, s.Body.position.x);
            hi = Mathf.Max(hi, s.Body.position.x);
            if ((s.Body.position.x - m.Body.position.x) * dir <= 0f) toward = false;
        }
        if (lo > hi) return false; // 묶음 밖 받침이 없음
        if (toward) return true;
        float reach = PieceTiers.HalfSize - GameConfig.CenterPullEdgeMargin;
        float x = q.Body.position.x;
        return x >= lo - reach && x <= hi + reach;
    }

    /// <summary>
    /// 이번 단계에 움직이거나 멈춘 블록의 가로 속도를 그 위에 얹힌 블록 전부에 그대로 준다.
    /// 위에서부터 적용해, 여러 층이 겹치면 가장 아래 블록의 속도가 남는다(묶음 전체가 한 덩어리로 움직임).
    /// 묶음 밖 블록에도 걸친 블록은 가로 속도를 0으로 붙잡아, 아래 블록 마찰에 끌려가지 않게 한다(#64).
    /// </summary>
    void ApplyCarries()
    {
        if (carries.Count == 0) return;
        carries.Sort((a, b) => b.piece.Body.position.y.CompareTo(a.piece.Body.position.y));
        foreach (var (piece, vx) in carries)
        {
            CollectStack(piece, vx == 0f ? 0f : Mathf.Sign(vx));
            for (int i = 1; i < stack.Count; i++)
            {
                // 자리 잡아 고정된 얹힌 블록도 이번 단계 동안은 풀어 함께 옮긴다. 다음 단계에 다시 고정된다.
                if (vx != 0f) Unlock(stack[i]);
                var v = stack[i].Body.linearVelocity;
                v.x = vx;
                stack[i].Body.linearVelocity = v;
            }
            foreach (var r in pinned)
            {
                var v = r.Body.linearVelocity;
                v.x = 0f;
                r.Body.linearVelocity = v;
            }
        }
    }

    /// <summary>
    /// 같은 층(중심 높이 차이가 반 칸 미만)에서 가로로 가장 가까운 받쳐진 블록. 없으면 null.
    /// side가 0이 아니면 그 쪽(부호)에 있는 블록만 본다 (빈자리 메우기, #175).
    /// </summary>
    Piece NearestInRow(Piece p, float side = 0f)
    {
        Piece best = null;
        float bestDx = float.MaxValue;
        var pos = p.Body.position;
        foreach (var q in spawner.Pieces)
        {
            if (q == null || q == p || !q.IsReleased || q.IsMerging || !q.IsSupported) continue;
            if (Mathf.Abs(q.Body.position.y - pos.y) >= PieceTiers.HalfSize) continue;
            if (side != 0f && (q.Body.position.x - pos.x) * side <= 0f) continue;
            float dx = Mathf.Abs(q.Body.position.x - pos.x);
            if (dx < bestDx)
            {
                bestDx = dx;
                best = q;
            }
        }
        return best;
    }

    /// <summary>가로로 멈춰 있으면 자리 잡은 것으로 기록하고 true. 아직 움직이는 중(머지 결과의 남은 속도 등)이면 다음 단계에 다시 본다.</summary>
    bool TrySettle(Piece p)
    {
        if (Mathf.Abs(p.Body.linearVelocity.x) >= GameConfig.CenterPullRestSpeed) return false;
        if (unbalanced.Contains(p)) return false; // 무게중심이 받침 밖인 블록은 고정하지 않고 넘어가게 둔다 (#103)
        settledOn[p] = new List<Piece>(weights.SupportersOf(p)).ToArray();
        settledY[p] = p.Body.position.y;
        settledAlone.Remove(p);
        settleOrder[p] = ++settleCount;
        if (!everSettled.Add(p)) resettled.Add(p);
        return true;
    }

    /// <summary>p와 s가 둘 다 같은 쪽으로 빈자리를 메우러 가는 블록이면 true (#175).</summary>
    bool FollowsRefill(Piece p, Piece s) =>
        refill.TryGetValue(p, out var a) && refill.TryGetValue(s, out var b) && a.dir == b.dir;

    /// <summary>빈자리 메우기를 마치고 그 자리에 다시 자리 잡는다. 아직 가로로 움직이면 다음 단계에 다시 본다 (#175).</summary>
    void SettleRefill(Piece p)
    {
        if (TrySettle(p)) refill.Remove(p);
    }

    /// <summary>자리 잡음 기록을 지운다.</summary>
    void Unsettle(Piece p)
    {
        settledOn.Remove(p);
        settledY.Remove(p);
        settledAlone.Remove(p);
        Unlock(p);
    }

    /// <summary>
    /// 층에 놓여 있는 블록이면 true (#195): 받쳐져 있고, 위아래로 움직이지 않으며, 자리 잡았다면 그 높이에서 벗어나지 않았다.
    /// 깨진 블록 위에서 떨어지는 중인 블록은 false.
    /// </summary>
    bool IsResting(Piece p) =>
        p.IsSupported
        && Mathf.Abs(p.Body.linearVelocity.y) <= GameConfig.CenterPullMaxFallSpeed
        && (!settledY.ContainsKey(p) || !HasFallen(p));

    /// <summary>자리 잡은 높이에서 CenterPullSettleDrop 넘게 벗어났으면 true (떨어짐). 착지 충격으로 튕기는 정도로는 false.</summary>
    bool HasFallen(Piece p) =>
        !settledY.TryGetValue(p, out float y) || Mathf.Abs(p.Body.position.y - y) > GameConfig.CenterPullSettleDrop;

    /// <summary>
    /// 자리 잡을 때 받쳐 주던 블록 중 하나라도 기울었거나 흔들리면 true (아래가 쓰러지는 중).
    /// 고정된 블록이 기운 받침 위에 똑바로 떠 있지 않게, 자리 잡음을 풀어 물리에 맡긴다.
    /// </summary>
    bool HasUnsteadySupporter(Piece p)
    {
        foreach (var s in settledOn[p])
            if (s != null && !IsUpright(s)) return true;
        return false;
    }

    /// <summary>
    /// 넘어가야 할 블록을 unbalanced에 모은다 (#103).
    /// 위에서부터 블록마다 "자기 + 위에 쌓인 블록"의 질량과 무게중심을 구한다. 여러 블록에 걸친 블록은 하중처럼 받침 수로 나눠 내려보낸다.
    /// 무게중심이 받침 윗면 범위(받침 블록 중심 ± 반폭, 토대 위면 토대 폭) 밖이면 그 블록이 받침 모서리를 축으로 넘어가야 한다.
    /// 그 블록과 위에 쌓인 블록 전부를 넣는다. 받침 접촉이 잠깐 끊긴(튕기는) 블록은 보지 않는다.
    /// 블록 하나만 받침 밖으로 넘친 경우(머지로 받침이 바뀜)도 여기에 걸린다.
    /// </summary>
    void FindUnbalanced()
    {
        unbalanced.Clear();
        byHeight.Clear();
        loadMass.Clear();
        loadMoment.Clear();
        foreach (var p in spawner.Pieces)
            if (p != null && p.IsReleased && !p.IsMerging) byHeight.Add(p);
        byHeight.Sort((a, b) => b.Body.position.y.CompareTo(a.Body.position.y));

        foreach (var p in byHeight)
        {
            loadMass.TryGetValue(p, out float m);
            loadMoment.TryGetValue(p, out float mx);
            m += p.Body.mass;
            mx += p.Body.mass * p.Body.position.x;
            loadMass[p] = m;
            loadMoment[p] = mx;

            var supporters = weights.SupportersOf(p);
            int count = supporters.Count + (weights.IsOnFoundation(p) ? 1 : 0);
            if (count == 0) continue;
            foreach (var s in supporters)
            {
                if (s == null) continue;
                loadMass.TryGetValue(s, out float sm);
                loadMoment.TryGetValue(s, out float smx);
                loadMass[s] = sm + m / count;
                loadMoment[s] = smx + mx / count;
            }
        }

        foreach (var p in byHeight)
        {
            if (unbalanced.Contains(p)) continue;
            if (!SupportRange(p, out float lo, out float hi)) continue;
            float com = loadMoment[p] / loadMass[p];
            if (com >= lo && com <= hi) continue;
            // p와 그 위에 쌓인 블록 전부가 함께 넘어간다
            stack.Clear();
            stack.Add(p);
            for (int i = 0; i < stack.Count; i++)
            {
                if (!unbalanced.Add(stack[i])) continue;
                if (riders.TryGetValue(stack[i], out var list)) stack.AddRange(list);
            }
        }
    }

    /// <summary>p를 받치는 윗면의 x 범위. 받침 블록들은 중심 ± 반폭, 토대에 닿았으면 토대 폭까지. 받침 접촉이 없으면 false.</summary>
    bool SupportRange(Piece p, out float lo, out float hi)
    {
        lo = float.MaxValue;
        hi = float.MinValue;
        if (weights.IsOnFoundation(p))
        {
            lo = GameConfig.FoundationCenterX - GameConfig.FoundationHalfWidth;
            hi = GameConfig.FoundationCenterX + GameConfig.FoundationHalfWidth;
        }
        foreach (var s in weights.SupportersOf(p))
        {
            if (s == null) continue;
            lo = Mathf.Min(lo, s.Body.position.x - PieceTiers.HalfSize);
            hi = Mathf.Max(hi, s.Body.position.x + PieceTiers.HalfSize);
        }
        return lo <= hi;
    }

    /// <summary>
    /// 혼자여서 자리 잡은 블록인데, 같은 층의 가장 가까운 블록이 자리 잡았고 맞닿아 있지 않으면 true (#83).
    /// 이웃이 아직 자리 잡지 않았으면 그 블록이 붙으러 오니 false.
    /// 이어진 바닥이 없어 맞닿는 자리까지 갈 수 없으면 false (#107: 먼저 놓인 블록이 나중 블록을 따라가지 않게).
    /// </summary>
    bool HasGapToSettledNeighbor(Piece p)
    {
        if (!settledAlone.Contains(p)) return false;
        var neighbor = NearestInRow(p);
        if (neighbor == null || !settledOn.ContainsKey(neighbor)) return false;
        if (HasRiders(p)) return false; // 위에 블록이 얹혀 있음: 기둥째 옆으로 가지 않는다 (#109)
        // 처음 자리 잡은 블록은 나중에 자리 잡은 이웃을 따라가지 않는다. 무너져 다시 내려앉은 블록(#83)만 따라간다 (#109)
        if (!resettled.Contains(p) && settleOrder[neighbor] > settleOrder[p]) return false;
        float x = p.Body.position.x;
        float gap = Mathf.Abs(neighbor.Body.position.x - x) - PieceTiers.BlockSize;
        if (gap <= GameConfig.CenterPullRejoinGap) return false;

        // 이어진 바닥 위에서 실제로 맞닿는 자리까지 갈 수 있을 때만 다시 붙는다(#107).
        // 떨어진 다른 기둥 위처럼 닿을 수 없는 이웃이면 그대로 둔다. 풀면 걸칠 수 있는 끝까지 따라가 고정이 풀린 채 남는다.
        if (!CanMove(p, out float lo, out float hi)) return false;
        float dir = Mathf.Sign(neighbor.Body.position.x - x);
        float touch = neighbor.Body.position.x - dir * PieceTiers.BlockSize;
        return (touch - Mathf.Clamp(touch, lo, hi)) * dir <= GameConfig.CenterPullStopDistance;
    }

    /// <summary>이번 단계에 p 위에 얹힌 블록이 있으면 true.</summary>
    bool HasRiders(Piece p) => riders.TryGetValue(p, out var list) && list.Count > 0;

    const RigidbodyConstraints2D Locked = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;

    /// <summary>
    /// 자리 잡은 블록의 가로 위치와 회전을 고정한다(위아래는 그대로). 착지 충격·위층 블록 마찰로 밀리거나
    /// 높은 기둥이 휘청이며 가운데 블록이 빠져나오지 않게 한다(#81, #84, #100).
    /// 회전은 가장 가까운 직각으로 바로잡은 뒤 고정한다(#179). 착지하며 살짝(CenterPullMaxAngle 이내) 흔들리는 순간에 고정돼도 기운 채 굳지 않는다.
    /// </summary>
    static void Lock(Piece p)
    {
        if (p.Body.constraints == Locked) return;
        var v = p.Body.linearVelocity;
        v.x = 0f;
        p.Body.linearVelocity = v;
        p.Body.angularVelocity = 0f;
        p.Body.rotation = Mathf.Round(p.Body.rotation / 90f) * 90f;
        p.Body.constraints = Locked;
    }

    /// <summary>고정을 푼다.</summary>
    static void Unlock(Piece p)
    {
        if (p != null && p.Body != null) p.Body.constraints = RigidbodyConstraints2D.None;
    }

    /// <summary>미끄러지기를 멈추고 가로 속도를 없앤다 (지나쳐 떨어지거나 옆 블록을 밀지 않게).</summary>
    void StopSliding(Piece p)
    {
        sliding.Remove(p);
        var v = p.Body.linearVelocity;
        v.x = 0f;
        p.Body.linearVelocity = v;
        carries.Add((p, 0f)); // 함께 옮기던 얹힌 블록도 멈춘다
    }

    /// <summary>움직여도 되는 블록이면 true와 갈 수 있는 x 범위를 낸다.</summary>
    bool CanMove(Piece p, out float lo, out float hi)
    {
        lo = float.NegativeInfinity;
        hi = float.PositiveInfinity;
        if (!p.IsSupported) return false;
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
        ExtendAlongRow(p, ref lo, ref hi);
        float reach = PieceTiers.HalfSize - GameConfig.CenterPullEdgeMargin;
        lo -= reach;
        hi += reach;
        return true;
    }

    /// <summary>
    /// 받침 블록 중심 범위(lo~hi)를 바로 아래 줄에서 옆으로 맞닿아 이어진 블록들까지 넓힌다 (#58).
    /// 물리 엔진에서 블록 높이·기울기가 미세하게 달라 실제로는 바로 옆 아래 블록에 닿지 않을 수 있다(1 mm 미만).
    /// 접촉만으로 범위를 정하면 이어진 바닥 위인데도 중간에 막힌다.
    /// 아래 줄 = 중심 높이가 p보다 한 칸 아래(±CenterPullRowTolerance), 받쳐지고 평평하게 멈춰 있는 블록.
    /// </summary>
    void ExtendAlongRow(Piece p, ref float lo, ref float hi)
    {
        float rowY = p.Body.position.y - PieceTiers.BlockSize;
        float join = PieceTiers.BlockSize + GameConfig.CenterPullRowJoinGap; // 이어진 것으로 보는 중심 간 거리
        bool grew = true;
        while (grew)
        {
            grew = false;
            foreach (var q in spawner.Pieces)
            {
                if (q == null || q == p || !q.IsReleased || q.IsMerging || !q.IsSupported) continue;
                if (Mathf.Abs(q.Body.position.y - rowY) > GameConfig.CenterPullRowTolerance) continue;
                if (!IsUpright(q) || Mathf.Abs(q.Body.linearVelocity.x) > GameConfig.CenterPullMaxSupportSpeed) continue;
                float x = q.Body.position.x;
                if (x < lo && lo - x <= join) { lo = x; grew = true; }
                else if (x > hi && x - hi <= join) { hi = x; grew = true; }
            }
        }
    }

    /// <summary>자리 잡은 뒤 받쳐 주던 블록이 모두 그대로 있으면 true (머지·파괴로 없어지면 다시 자리 잡는다).</summary>
    bool IsStillSettled(Piece p)
    {
        if (!settledOn.TryGetValue(p, out var supporters)) return false;
        foreach (var s in supporters)
            if (s == null || s.IsMerging) { Unsettle(p); return false; }
        return true;
    }

    static bool IsUpright(Piece p)
    {
        float a = Mathf.Repeat(p.Body.rotation, 90f);
        // 모서리로 기대 있거나 흔들리는 블록은 끌지 않는다 (끌면 흔들림이 계속됨)
        return Mathf.Min(a, 90f - a) <= GameConfig.CenterPullMaxAngle && Mathf.Abs(p.Body.angularVelocity) <= GameConfig.CenterPullMaxSpinSpeed;
    }

    /// <summary>
    /// 함께 움직일 블록(stack) 각각에서 dir 쪽으로 maxDistance 안에 있는 가장 가까운 옆 블록까지의 거리 (없으면 무한대).
    /// 아래·위 접촉과 묶음 안의 블록은 제외.
    /// </summary>
    float StackSideGap(float dir, float maxDistance)
    {
        float gap = float.PositiveInfinity;
        foreach (var p in stack)
        {
            int n = p.Collider.Cast(new Vector2(dir, 0f), hits, maxDistance, true);
            for (int i = 0; i < n; i++)
            {
                var h = hits[i];
                if (Mathf.Abs(h.normal.x) < 0.7f) continue; // 아래·위 접촉
                if (h.collider.TryGetComponent(out Piece other) && !stackSet.Contains(other)) gap = Mathf.Min(gap, h.distance);
            }
        }
        return gap;
    }
}
