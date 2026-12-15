/// <summary>게임오버 판정: 경계선 위에 OverLineLimit초 이상 머문 조각이 있는지 본다.</summary>
public class GameOverWatcher
{
    readonly PieceSpawner spawner;

    public GameOverWatcher(PieceSpawner pieceSpawner) => spawner = pieceSpawner;

    public bool IsOverLimit()
    {
        spawner.RemoveMissing();
        var pieces = spawner.Pieces;
        for (int i = pieces.Count - 1; i >= 0; i--)
            if (pieces[i].OverLineTime >= GameConfig.OverLineLimit) return true;
        return false;
    }
}
