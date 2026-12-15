using System;
using UnityEngine;

/// <summary>머지 한 번의 결과: 만들어진 단계와 위치, 합쳐진 두 조각의 위치·반지름.</summary>
public readonly struct MergeInfo
{
    public readonly int ResultTier;
    public readonly Vector2 Position;
    public readonly Vector2 SourceA;
    public readonly Vector2 SourceB;
    public readonly float SourceRadius;

    public MergeInfo(int resultTier, Vector2 position, Vector2 sourceA, Vector2 sourceB, float sourceRadius)
    {
        ResultTier = resultTier;
        Position = position;
        SourceA = sourceA;
        SourceB = sourceB;
        SourceRadius = sourceRadius;
    }
}

/// <summary>머지를 실행한다: 두 조각을 없애고 두 점의 중간에 다음 단계 조각을 만든 뒤 Merged를 알린다.</summary>
public class MergeResolver
{
    readonly GameManager game;
    readonly PieceSpawner spawner;

    /// <summary>머지 직후. 점수(ScoreKeeper)와 반짝임 효과(MergeFlash)가 구독한다.</summary>
    public event Action<MergeInfo> Merged;

    public MergeResolver(GameManager owner, PieceSpawner pieceSpawner)
    {
        game = owner;
        spawner = pieceSpawner;
    }

    public bool TryMerge(Piece a, Piece b)
    {
        if (!game.IsPlaying || !MergeRules.CanMerge(a, b)) return false;

        a.IsMerging = true;
        b.IsMerging = true;

        int nextTier = MergeRules.ResultTier(a.Tier);
        Vector2 posA = a.Body.position;
        Vector2 posB = b.Body.position;
        Vector2 mid = (posA + posB) * 0.5f;
        Vector2 velocity = (a.Body.linearVelocity + b.Body.linearVelocity) * 0.5f;
        float radius = PieceTiers.Get(a.Tier).Radius;

        spawner.Despawn(a);
        spawner.Despawn(b);

        var merged = spawner.Spawn(nextTier, mid);
        merged.Body.linearVelocity = velocity;

        Merged?.Invoke(new MergeInfo(nextTier, mid, posA, posB, radius));
        return true;
    }
}
