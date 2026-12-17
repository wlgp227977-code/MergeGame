/// <summary>
/// 구조물 갱신 순서를 한곳에서 관리한다 (docs/game-design.md 7장, 9장 PhysicsSystem).
/// 머지와 붕괴는 서로 영향을 주므로 물리 단계마다 아래 순서로만 갱신한다.
///
///   [Unity 2D 물리]  4. 위쪽 블록 낙하 · 5. 충돌 처리 (직전 물리 단계에서 끝남)
///   Step()          ↳ 토대 밖으로 떨어진 블록 제거
///                   6. 하중 재계산 (WeightSystem: 지금 접촉 기준)
///                   ↳ 높이 기록 (HeightSystem: 받쳐진 블록만, 머지·파괴 전 위치)
///                   ↳ 옆 블록에 붙이기 (CenterPull: 새로 놓인 블록을 같은 층 가장 가까운 블록 옆으로, #36 #38)
///                   7. 초과 블록 균열 · 8. 파괴 (CrackSystem) → 추가 낙하는 다음 물리 단계
///                   9. 연쇄 머지 검사 = 1. 머지 발생 · 2. 기존 블록 제거 · 3. 결과물 생성 (MergeResolver)
///   [Unity 2D 물리]  → 제거·파괴로 빈 자리에 위쪽 블록이 떨어지고, 다음 Step에서 다시 6부터.
///
/// 움직이는 블록(정지 전)의 하중: 따로 기다리지 않고 지금 닿아 있는 접촉으로 바로 계산한다.
/// 공중에 있는 블록은 접촉이 없어 하중을 주고받지 않는다. 대신 튕기거나 흔들려 접촉이 잠깐 끊기는 경우
/// 균열이 바로 회복되지 않도록, 균열은 하중이 CrackRecoveryDelay 동안 계속 한계 아래일 때만 회복된다.
/// </summary>
public class StructureSystem
{
    readonly GameManager game;
    readonly PieceSpawner spawner;
    readonly WeightSystem weights;
    readonly CenterPull centerPull;
    readonly HeightSystem height;
    readonly CrackSystem cracks;
    readonly MergeResolver merger;

    public StructureSystem(GameManager owner, PieceSpawner pieceSpawner, WeightSystem weightSystem, HeightSystem heightSystem, CrackSystem crackSystem, MergeResolver mergeResolver)
    {
        game = owner;
        spawner = pieceSpawner;
        weights = weightSystem;
        centerPull = new CenterPull(pieceSpawner, weightSystem);
        height = heightSystem;
        cracks = crackSystem;
        merger = mergeResolver;
        merger.Replaced += centerPull.OnMerged;
    }

    /// <summary>물리 단계(FixedUpdate)마다 한 번 호출한다.</summary>
    public void Step(float dt)
    {
        if (game.IsPlaying) spawner.DespawnOutOfBounds();
        weights.Tick();
        height.Tick();
        if (game.IsPlaying) centerPull.Tick(dt);
        cracks.Tick(dt);
        merger.Tick();
    }
}
