using UnityEngine;

/// <summary>점수: 머지로 만들어진 단계의 점수를 더하고 HUD에 보여 준다.</summary>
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

    void OnMerged(int tier, Vector2 position) => Add(PieceTiers.Get(tier).Score);

    void Add(int amount)
    {
        Score += amount;
        hud.SetScore(Score);
    }
}
