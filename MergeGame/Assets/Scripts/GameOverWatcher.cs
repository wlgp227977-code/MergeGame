/// <summary>
/// 게임 오버 판정 (docs/game-design.md 2장): 토대 아래로 떨어진 블록의 무게 합이 FallenWeightLimit(50) 이상이면 끝.
/// 떨어진 블록은 PieceSpawner가 지우기 직전에 알려 주고, 여기서 무게를 더해 HUD에 보여 준다.
/// 한 판(씬)마다 새로 만들어지므로 재시작하면 합은 0부터 다시 센다.
/// </summary>
public class GameOverWatcher
{
    readonly Hud hud;

    public float FallenWeight { get; private set; }
    public bool IsOver => FallenWeight >= GameConfig.FallenWeightLimit;

    public GameOverWatcher(PieceSpawner spawner, Hud fallenHud)
    {
        hud = fallenHud;
        spawner.FellOff += OnFellOff;
        hud.SetFallen(FallenWeight, GameConfig.FallenWeightLimit);
    }

    void OnFellOff(int tier)
    {
        FallenWeight += PieceTiers.Get(tier).weight;
        hud.SetFallen(FallenWeight, GameConfig.FallenWeightLimit);
    }
}
