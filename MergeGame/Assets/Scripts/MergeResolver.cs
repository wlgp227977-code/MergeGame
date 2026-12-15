using System;
using UnityEngine;

/// <summary>머지를 실행한다: 두 조각을 없애고 두 점의 중간에 다음 단계 조각을 만든 뒤 Merged를 알린다.</summary>
public class MergeResolver
{
    readonly GameManager game;
    readonly PieceSpawner spawner;

    /// <summary>머지 직후 (만들어진 단계, 위치). 점수가 구독한다.</summary>
    // [변형 자리] 결과물 생성 위치 우선순위(낮은 Y → 토대 중앙 거리 → 고유 ID)와 연쇄 머지 검사(docs/game-design.md 4장)는 TryMerge에서 바꾼다.
    public event Action<int, Vector2> Merged;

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
        Vector2 mid = (a.Body.position + b.Body.position) * 0.5f;
        Vector2 velocity = (a.Body.linearVelocity + b.Body.linearVelocity) * 0.5f;

        spawner.Despawn(a);
        spawner.Despawn(b);

        var merged = spawner.Spawn(nextTier, mid);
        merged.Body.linearVelocity = velocity;

        Merged?.Invoke(nextTier, mid);
        return true;
    }
}
