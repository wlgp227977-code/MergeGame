using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 하중 계산 (docs/game-design.md 5장).
/// 블록마다 자기를 받치는 블록(지지 블록)을 물리 접촉에서 찾고, 위에서 아래로
/// "자기 무게 + 위에서 받은 하중"을 지지 블록 수로 균등하게 나눠 내려보낸다.
/// 토대도 지지 블록 하나로 센다(한계 없음). 받은 하중이 지지 한계를 넘으면 초과 상태가 된다.
/// 특수 합금(무제한)은 초과 검사를 하지 않는다. 접촉 면적·하중 집중은 고려하지 않는다(추후 확장).
/// </summary>
public class WeightSystem
{
    readonly PieceSpawner spawner;

    readonly List<Piece> order = new List<Piece>();
    readonly Dictionary<Piece, List<Piece>> supporters = new Dictionary<Piece, List<Piece>>();
    readonly Dictionary<Piece, int> supportCount = new Dictionary<Piece, int>();
    readonly HashSet<Piece> onFoundation = new HashSet<Piece>();
    readonly ContactPoint2D[] contacts = new ContactPoint2D[32];

    static readonly List<Piece> NoSupporters = new List<Piece>();

    /// <summary>이번 단계에 p를 받치는 블록들 (토대 제외).</summary>
    public IReadOnlyList<Piece> SupportersOf(Piece p) => supporters.TryGetValue(p, out var list) ? list : NoSupporters;

    /// <summary>이번 단계에 p가 토대에 직접 닿아 있는지.</summary>
    public bool IsOnFoundation(Piece p) => onFoundation.Contains(p);

    public WeightSystem(PieceSpawner pieceSpawner)
    {
        spawner = pieceSpawner;
    }

    /// <summary>물리 단계마다 모든 블록의 받는 하중과 초과 여부를 다시 계산한다. 게임 오버 뒤에도 계산만 한다(디버그 표시가 실제와 맞도록).</summary>
    public void Tick()
    {
        order.Clear();
        foreach (var p in spawner.Pieces)
            if (p != null && p.IsReleased && !p.IsMerging) order.Add(p);

        supporters.Clear();
        supportCount.Clear();
        onFoundation.Clear();
        foreach (var p in order)
        {
            var list = new List<Piece>();
            bool onGround = FindSupporters(p, list);
            supporters[p] = list;
            supportCount[p] = list.Count + (onGround ? 1 : 0);
            if (onGround) onFoundation.Add(p);
            p.Load = 0f;
        }

        // 위에 있는 블록부터: 지지 블록은 항상 더 아래에 있으므로 받은 하중이 먼저 확정된다.
        order.Sort((a, b) => b.Body.position.y.CompareTo(a.Body.position.y));

        // 받침 여부는 아래에서 위로: 토대에 닿았거나, 받쳐진 블록 위에 있을 때만 받쳐진 것이다.
        // 공중의(떨어지는) 블록 위에 얹힌 블록은 받쳐지지 않은 것으로 본다 (#30).
        for (int i = order.Count - 1; i >= 0; i--)
        {
            var p = order[i];
            bool supported = onFoundation.Contains(p);
            foreach (var s in supporters[p]) supported |= s.IsSupported;
            p.IsSupported = supported;
        }

        foreach (var p in order)
        {
            int count = supportCount[p];
            if (count == 0) continue; // 공중에 있음(낙하 중): 아무에게도 하중을 주지 않는다
            float share = (PieceTiers.Get(p.Tier).weight + p.Load) / count;
            foreach (var s in supporters[p]) s.Load += share;
        }

        foreach (var p in order)
        {
            var data = PieceTiers.Get(p.Tier);
            p.IsOverloaded = !data.isUnlimited && p.Load > data.loadLimit + GameConfig.LoadEpsilon;
        }
    }

    /// <summary>
    /// p의 아랫면 쪽에서 닿아 있는 블록을 지지 블록으로 모은다. 토대(블록이 아닌 콜라이더)에 닿아 있으면 true.
    /// 접촉점이 p 중심보다 충분히 아래에 있고, 상대 블록 중심이 p보다 반 칸 이상 아래에 있어야 지지로 본다(옆면 접촉 제외).
    /// 옆면끼리 맞닿아도 접촉점이 옆면 아래 모서리에 생겨 접촉점 조건만으로는 걸러지지 않는다.
    /// 같은 층 블록은 물리 오차로 중심 높이가 미세하게 달라, "조금이라도 아래"를 기준으로 하면 옆 블록이 지지로 끼어 하중이 옆으로 넘어간다(#80).
    /// </summary>
    bool FindSupporters(Piece p, List<Piece> result)
    {
        bool onGround = false;
        int n = p.Collider.GetContacts(contacts);
        float centerY = p.Body.position.y;
        for (int i = 0; i < n; i++)
        {
            var c = contacts[i];
            if (c.point.y > centerY - GameConfig.SupportContactDepth) continue;

            var other = c.collider == p.Collider ? c.otherCollider : c.collider;
            if (other == null) continue;
            if (!other.TryGetComponent(out Piece below))
            {
                if (!other.isTrigger) onGround = true;
                continue;
            }
            if (below == p || !below.IsReleased || below.IsMerging) continue;
            if (centerY - below.Body.position.y < PieceTiers.HalfSize) continue; // 같은 층 옆 블록 (#80)
            if (!result.Contains(below)) result.Add(below);
        }
        return onGround;
    }
}
