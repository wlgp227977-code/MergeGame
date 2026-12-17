using System;
using UnityEngine;

/// <summary>
/// 점수 (#165, docs/game-design.md 8장 '점수'). 높이 기록과 별개로 쌓인다. 감점은 없다.
/// - 머지 점수: 만들어진 단계(0부터)가 t이면 MergeScoreBase × 2^t. 단계가 하나 오를 때마다 두 배라서
///   낮은 단계를 자주 합치는 것보다 높은 단계를 만드는 쪽이 낫다.
/// - 높이 보너스: 이번 판 최고 높이(HeightSystem.RunBest)가 5m, 10m, ...를 처음 넘을 때 한 번씩,
///   k번째 구간은 HeightScorePerStep × k. 지금 높이가 아니라 최고 높이를 보므로 무너진 뒤 다시 올라가도 또 받지 않는다.
/// BEST SCORE는 이 컴퓨터에 저장해 재시작·게임을 다시 켠 뒤에도 남는다. 게임 오버 뒤에는 점수가 오르지 않는다.
/// </summary>
public class ScoreSystem
{
    public const string BestScoreKey = "MergeGame.BestScore";

    readonly GameManager game;
    readonly HeightSystem height;
    readonly Hud hud;

    public int Score { get; private set; }
    public int Best { get; private set; }

    int heightSteps; // 이미 보너스를 준 높이 구간 수
    bool recordedThisRun;

    public ScoreSystem(GameManager owner, HeightSystem heightSystem, MergeResolver merger, Hud scoreHud)
    {
        game = owner;
        height = heightSystem;
        hud = scoreHud;
        Best = PlayerPrefs.GetInt(BestScoreKey, 0);
        _ = ScoreRecords.Entries; // 기록(#167)을 지금 읽어, 예전 최고 점수를 이번 판의 갱신보다 먼저 옮겨 두게 한다
        merger.Merged += OnMerged;
        hud.SetScore(Score, Best);
    }

    public static int MergePoints(int tier) => GameConfig.MergeScoreBase << Mathf.Clamp(tier, 0, 20);

    /// <summary>높이 기록 뒤 물리 단계마다 호출한다.</summary>
    public void Tick()
    {
        if (!game.IsPlaying) return;

        int reached = Mathf.FloorToInt(height.RunBest / GameConfig.HeightScoreStep);
        while (heightSteps < reached)
        {
            heightSteps++;
            int points = GameConfig.HeightScorePerStep * heightSteps;
            float meters = heightSteps * GameConfig.HeightScoreStep;
            var at = new Vector2(GameConfig.FoundationCenterX, GameConfig.FoundationTopY + meters);
            Add(points, at, $"+{points}  {meters:0} m!", true);
        }
    }

    void OnMerged(int tier, Vector2 position)
    {
        if (!game.IsPlaying) return;
        int points = MergePoints(tier);
        Add(points, position, $"+{points}", false);
    }

    void Add(int points, Vector2 at, string popup, bool big)
    {
        Score += points;
        if (Score > Best)
        {
            Best = Score;
            PlayerPrefs.SetInt(BestScoreKey, Best);
            // 최고 점수 갱신 기록 (#167): 이번 판의 첫 갱신은 새 줄로, 이후 갱신은 그 줄을 고친다
            if (recordedThisRun) ScoreRecords.UpdateLatest(Best, DateTime.Now);
            else ScoreRecords.Add(Best, DateTime.Now);
            recordedThisRun = true;
        }
        hud.SetScore(Score, Best);
        hud.ShowScorePopup(at, popup, big);
    }

    /// <summary>최고 점수를 디스크에 쓴다 (게임 오버·재시작 때).</summary>
    public void SaveBest() => PlayerPrefs.Save();
}
