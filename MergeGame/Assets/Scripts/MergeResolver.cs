using System;
using UnityEngine;

/// <summary>
/// 머지 실행 (docs/game-design.md 4-3장 처리 순서):
/// 인접 확인 → 머지 가능 검사 → 결과물 위치 결정 → 기존 블록 2개 제거 → 결과물 생성 → 다음 물리 단계에서 연쇄 머지 검사.
/// </summary>
public class MergeResolver
{
    readonly GameManager game;
    readonly PieceSpawner spawner;

    /// <summary>머지 직후 (만들어진 등급, 위치). 점수가 구독한다.</summary>
    public event Action<int, Vector2> Merged;

    /// <summary>
    /// 머지로 블록이 바뀐 직후 (결과 자리 블록, 함께 지워진 블록, 결과 블록). 지워진 블록은 이번 프레임 끝까지 남아 있다.
    /// 블록 정렬(CenterPull)이 결과 블록에 자리 잡음 기록을 넘겨준다 (#117).
    /// </summary>
    public event Action<Piece, Piece, Piece> Replaced;

    public MergeResolver(GameManager owner, PieceSpawner pieceSpawner)
    {
        game = owner;
        spawner = pieceSpawner;
    }

    /// <summary>
    /// 물리 단계마다 맞닿은(면·모서리) 같은 등급 블록 쌍을 찾아 머지한다.
    /// 결과물이 다시 같은 등급과 맞닿아 있으면 다음 단계에서 이어서 머지된다(연쇄 머지).
    /// 한 블록이 여러 이웃과 맞닿으면 고유 ID가 낮은 쌍부터 처리한다(목록이 생성 순서 = ID 순).
    /// </summary>
    public void Tick()
    {
        if (!game.IsPlaying) return;

        spawner.RemoveMissing();
        var pieces = spawner.Pieces;
        // 머지하면 목록이 바뀌므로 이번 단계의 블록을 복사해 본다. 머지된 블록은 IsMerging으로 걸러진다.
        var snapshot = new Piece[pieces.Count];
        for (int i = 0; i < snapshot.Length; i++) snapshot[i] = pieces[i];

        for (int i = 0; i < snapshot.Length; i++)
        for (int j = i + 1; j < snapshot.Length; j++)
        {
            var a = snapshot[i];
            var b = snapshot[j];
            if (!MergeRules.CanMerge(a, b) || !MergeRules.AreTouching(a, b)) continue;
            Merge(a, b);
            break; // a는 사라졌다
        }
    }

    void Merge(Piece a, Piece b)
    {
        a.IsMerging = true;
        b.IsMerging = true;

        int nextTier = MergeRules.ResultTier(a.Tier);
        var site = MergeRules.ChooseResultSite(a, b);
        Vector2 position = site.Body.position;
        float rotation = site.Body.rotation;
        Vector2 velocity = site.Body.linearVelocity;

        spawner.Despawn(a);
        spawner.Despawn(b);

        var merged = spawner.Spawn(nextTier, position, rotation);
        merged.Body.linearVelocity = velocity;
        Replaced?.Invoke(site, site == a ? b : a, merged);
        Sfx.Play(Sfx.Sound.Merge); // 머지 효과음 (#91)

        Merged?.Invoke(nextTier, position);
    }
}
