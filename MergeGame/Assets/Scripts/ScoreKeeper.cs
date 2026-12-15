using UnityEngine;

/// <summary>점수: 머지로 만들어진 자재의 무게를 더하고 HUD에 보여 준다. (임시: 자재 데이터에 점수가 없어 무게를 쓴다. #19 높이 UI로 대체)</summary>
// [변형 자리] 현재·최고 높이 기록(docs/game-design.md 8장)은 점수 대신 이 역할을 맡는다.
public class ScoreKeeper
{
    readonly Hud hud;

    public int Score { get; private set; }

    public ScoreKeeper(Hud scoreHud, MergeResolver merges)
    {
        hud = scoreHud;
        merges.Merged += OnMerged;
    }

    void OnMerged(int tier, Vector2 position) => Add(Mathf.RoundToInt(PieceTiers.Get(tier).weight));

    void Add(int amount)
    {
        Score += amount;
        hud.SetScore(Score);
    }
}
