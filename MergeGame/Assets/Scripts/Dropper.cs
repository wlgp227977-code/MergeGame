using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// 드롭: 마우스 x를 따라 대기 조각을 움직이고, 클릭(또는 E키, #131)하면 떨어뜨린다. 다음 조각 미리보기를 관리한다.
/// 토대 너비로 막지 않아 토대 밖(떨어지는 곳)에도 놓을 수 있다 (#121).
/// 투하 높이는 따라가기 위치가 올라간 만큼(CameraFollow.Lift) 함께 올라간다 (#32).
/// 미리보기는 실제 카메라를 따라가(CameraFollow.ViewLift) 화면을 내려 봐도 같은 자리에 보인다 (#111).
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

    public void Init(GameManager owner, PieceSpawner pieceSpawner, GameInput gameInput, Sprite blockSprite)
    {
        game = owner;
        spawner = pieceSpawner;
        input = gameInput;
        cam = Camera.main;

        var go = new GameObject("NextPreview");
        go.transform.SetParent(transform, false);
        go.transform.position = GameConfig.NextPreviewPos;
        nextPreview = go.AddComponent<SpriteRenderer>();
        nextPreview.sprite = blockSprite;

        NextTier = RollTier();
        SpawnCurrent();
    }

    static int RollTier() => Random.Range(0, PieceTiers.DroppableCount);

    void SpawnCurrent()
    {
        int tier = NextTier;
        NextTier = RollTier();
        Current = spawner.Spawn(tier, new Vector2(x, DropY), released: false);
        UpdatePreview();
    }

    void UpdatePreview()
    {
        PieceTiers.ApplyLook(nextPreview, NextTier);
        nextPreview.transform.localScale = Vector3.one * PieceTiers.BlockSize;
    }

    static float DropY => GameConfig.DropY + CameraFollow.Lift;

    void LateUpdate()
    {
        // 카메라가 움직인 뒤에 미리보기를 화면의 같은 자리에 둔다.
        nextPreview.transform.position = GameConfig.NextPreviewPos + Vector2.up * CameraFollow.ViewLift;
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
        Current.transform.position = new Vector2(x, DropY);

        if (input.Drop.WasPressedThisFrame() && !ClickedUi())
            DropAt(Current.transform.position.x);
    }

    /// <summary>이번 프레임 마우스 클릭이 KEYS 버튼(#133) 같은 UI 위에서 눌렸는지. E키 투하는 막지 않는다.</summary>
    static bool ClickedUi()
    {
        var mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return false;
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }

    /// <summary>대기 조각을 지정한 x에서 떨어뜨린다. 쿨다운 중이거나 게임오버면 무시.</summary>
    public void DropAt(float worldX)
    {
        if (!game.IsPlaying || Current == null || cooldown > 0f) return;
        Current.transform.position = new Vector2(worldX, DropY);
        Current.Release();
        Current = null;
        cooldown = GameConfig.DropCooldown;
    }
}
