using System;
using UnityEngine;

/// <summary>
/// 높이 기록 (docs/game-design.md 8장). 점수(ScoreSystem, #165)와 별개로 높이를 기록한다.
/// CURRENT HEIGHT = 토대 표면부터 가장 높은 블록 꼭대기까지 (1 유닛 = 1 m).
/// 받쳐지지 않은 블록(투하 직후 떨어지는 중, 튕겨 공중에 뜬 블록, 공중의 블록 위에 얹힌 블록)과
/// 아래로 빠르게 움직이는 블록(무너지는 중)은 높이에서 뺀다.
/// BEST HEIGHT = 현재 높이가 기록을 넘을 때만 갱신. 무너지거나 머지로 낮아져도 유지하고,
/// 이 컴퓨터에 저장해 재시작(R)·게임을 다시 켠 뒤에도 남는다(#19 결정).
/// RunBest = 이번 플레이의 최고 높이 (#69). 규칙은 BEST HEIGHT와 같지만 저장하지 않고 0에서 시작한다.
/// 재시작은 씬을 다시 불러와 이 객체가 새로 만들어지므로 저절로 0이 된다. 최고 높이 표시선이 쓴다.
/// 게임 오버 뒤에는 둘 다 갱신하지 않는다.
/// BEST HEIGHT를 넘을 때마다 달성 시각과 함께 RECORDS 목록(#97)에도 남긴다.
/// </summary>
public class HeightSystem
{
    public const string BestHeightKey = "MergeGame.BestHeight";

    readonly GameManager game;
    readonly PieceSpawner spawner;
    readonly Hud hud;

    public float Current { get; private set; }
    public float Best { get; private set; }
    public float RunBest { get; private set; }

    bool recordedThisRun;

    public HeightSystem(GameManager owner, PieceSpawner pieceSpawner, Hud heightHud)
    {
        game = owner;
        spawner = pieceSpawner;
        hud = heightHud;
        Best = PlayerPrefs.GetFloat(BestHeightKey, 0f);
        _ = HeightRecords.Entries; // 기록(#97)을 지금 읽어, 예전 최고 높이를 이번 판의 갱신보다 먼저 옮겨 두게 한다
        hud.SetHeights(Current, Best);
    }

    /// <summary>하중 계산 직후(받침 여부가 정해진 뒤) 물리 단계마다 호출한다.</summary>
    public void Tick()
    {
        if (!game.IsPlaying) return;

        float top = GameConfig.FoundationTopY;
        foreach (var p in spawner.Pieces)
        {
            if (p == null || !p.IsReleased || p.IsMerging || !p.IsSupported) continue;
            if (p.Body.linearVelocity.y < -GameConfig.HeightFallSpeed) continue;
            top = Mathf.Max(top, p.Collider.bounds.max.y);
        }

        Current = Mathf.Max(0f, top - GameConfig.FoundationTopY);
        if (Current > RunBest) RunBest = Current;
        if (Current > Best)
        {
            Best = Current;
            PlayerPrefs.SetFloat(BestHeightKey, Best);
            RecordBest();
        }
        hud.SetHeights(Current, Best);
    }

    /// <summary>최고 기록을 디스크에 쓴다 (게임 오버·재시작 때).</summary>
    public void SaveBest() => PlayerPrefs.Save();

    // 최고 높이 갱신 기록 (#97): 이번 판의 첫 갱신은 새 줄로, 이후 갱신은 그 줄을 고친다
    void RecordBest()
    {
        if (recordedThisRun) HeightRecords.UpdateLatest(Best, DateTime.Now);
        else HeightRecords.Add(Best, DateTime.Now);
        recordedThisRun = true;
    }
}
