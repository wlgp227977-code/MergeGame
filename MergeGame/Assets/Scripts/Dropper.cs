using UnityEngine;

/// <summary>
/// 드롭: 마우스 x를 따라 대기 조각을 움직이고, 클릭하면 떨어뜨린다. 다음 조각 미리보기를 관리한다.
/// [변형 자리] 건축자재 투하(docs/game-design.md 2장, 투하 방식은 미정)는 이 클래스에서 바꾼다.
/// </summary>
public class Dropper : MonoBehaviour
{
    public int NextTier { get; private set; }
    public Piece Current { get; private set; }

    GameManager game;
    PieceSpawner spawner;
    GameInput input;
    Camera cam;
    SpriteRenderer nextPreview;
    float cooldown;
    float x;

    public void Init(GameManager owner, PieceSpawner pieceSpawner, GameInput gameInput, Sprite circle)
    {
        game = owner;
        spawner = pieceSpawner;
        input = gameInput;
        cam = Camera.main;

        var go = new GameObject("NextPreview");
        go.transform.SetParent(transform, false);
        go.transform.position = GameConfig.NextPreviewPos;
        nextPreview = go.AddComponent<SpriteRenderer>();
        nextPreview.sprite = circle;

        NextTier = RollTier();
        SpawnCurrent();
    }

    static int RollTier() => Random.Range(0, PieceTiers.DroppableCount);

    void SpawnCurrent()
    {
        int tier = NextTier;
        NextTier = RollTier();
        Current = spawner.Spawn(tier, new Vector2(ClampX(x, tier), GameConfig.DropY), released: false);
        UpdatePreview();
    }

    void UpdatePreview()
    {
        PieceTiers.ApplyLook(nextPreview, NextTier);
        nextPreview.transform.localScale = Vector3.one * (PieceTiers.Get(NextTier).Radius * 2f);
    }

    static float ClampX(float worldX, int tier)
    {
        float limit = GameConfig.ContainerHalfWidth - PieceTiers.Get(tier).Radius - 0.01f;
        return Mathf.Clamp(worldX, -limit, limit);
    }

    void Update()
    {
        if (!game.IsPlaying) return;

        if (cam != null)
        {
            Vector2 screen = input.Point.ReadValue<Vector2>();
            x = cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -cam.transform.position.z)).x;
        }

        if (cooldown > 0f)
        {
            cooldown -= Time.deltaTime;
            if (cooldown <= 0f) SpawnCurrent();
            return;
        }

        if (Current == null) return;
        Current.transform.position = new Vector2(ClampX(x, Current.Tier), GameConfig.DropY);

        if (input.Drop.WasPressedThisFrame())
            DropAt(Current.transform.position.x);
    }

    /// <summary>대기 조각을 지정한 x에서 떨어뜨린다. 쿨다운 중이거나 게임오버면 무시.</summary>
    public void DropAt(float worldX)
    {
        if (!game.IsPlaying || Current == null || cooldown > 0f) return;
        Current.transform.position = new Vector2(ClampX(worldX, Current.Tier), GameConfig.DropY);
        Current.Release();
        Current = null;
        cooldown = GameConfig.DropCooldown;
    }
}
