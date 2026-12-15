using UnityEngine;

/// <summary>점수: 머지로 만들어진 단계의 점수를 더하고 HUD에 보여 준다.</summary>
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
