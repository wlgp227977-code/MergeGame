using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 균열·파괴 (docs/game-design.md 6장).
/// 하중 초과 블록은 바로 부서지지 않고 균열 타이머가 돈다: 0초 첫 균열 → 1초 확대 → 2초 심각 → 3초 파괴.
/// 하중이 한계 아래로 돌아와 CrackRecoveryDelay 동안 유지되면 타이머가 0으로 돌아가고 균열이 사라진다(완전 회복, #17 결정).
/// 그 사이(접촉이 잠깐 끊긴 동안)에는 타이머가 멈춘 채 균열 단계가 유지된다(#18).
/// 같은 물리 단계에 3초가 된 블록은 함께 부서지고, 위쪽 구조물은 물리로 떨어진 뒤 다음 단계에서 하중이 다시 계산된다.
/// 특수 합금은 하중 초과가 되지 않으므로 균열·파괴가 없다.
/// </summary>
public class CrackSystem
{
    readonly GameManager game;
    readonly PieceSpawner spawner;
    readonly Sprite debrisSprite;
    readonly List<Piece> breaking = new List<Piece>();

    /// <summary>블록이 부서진 직후 (등급, 위치).</summary>
    public event Action<int, Vector2> Broken;

    public CrackSystem(GameManager owner, PieceSpawner pieceSpawner, Sprite debris)
    {
        game = owner;
        spawner = pieceSpawner;
        debrisSprite = debris;
    }

    public void Tick(float dt)
    {
        if (!game.IsPlaying) return;

        breaking.Clear();
        foreach (var p in spawner.Pieces)
        {
            if (p == null || !p.IsReleased || p.IsMerging) continue;

            if (p.IsOverloaded)
            {
                p.CrackTime += dt;
                p.UnderLimitTime = 0f;
            }
            else
            {
                p.UnderLimitTime += dt;
                if (p.UnderLimitTime >= GameConfig.CrackRecoveryDelay) p.CrackTime = 0f;
            }
            p.SetCrackStage(StageOf(p));
            if (p.IsOverloaded && p.CrackTime >= GameConfig.CrackBreakTime) breaking.Add(p);
        }

        foreach (var p in breaking) Break(p);
    }

    /// <summary>0 = 균열 없음, 1 = 첫 균열, 2 = 확대, 3 = 심각.</summary>
    static int StageOf(Piece p)
    {
        if (p.CrackTime <= 0f) return 0;
        return Mathf.Clamp(1 + Mathf.FloorToInt(p.CrackTime / GameConfig.CrackStageInterval), 1, 3);
    }

    void Break(Piece p)
    {
        int tier = p.Tier;
        Vector2 position = p.Body.position;
        Debris.Burst(position, p.Body.rotation, PieceTiers.Get(tier).color, debrisSprite);
        spawner.Despawn(p);
        Sfx.Play(Sfx.Sound.Break); // 깨짐 효과음 (#119)
        Broken?.Invoke(tier, position);
    }
}
