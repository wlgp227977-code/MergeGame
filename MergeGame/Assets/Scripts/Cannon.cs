using UnityEngine;

/// <summary>
/// 화면 좌측 하단의 대포. 포신이 마우스 방향을 실시간으로 따라가고, 예상 궤적을 점선으로 그리며,
/// 클릭하면 장전된 대포알을 발사한다. 다음 대포알 미리보기도 관리한다.
/// </summary>
public class Cannon : MonoBehaviour
{
    public int NextTier { get; private set; }
    /// <summary>포구에 장전된(아직 발사하지 않은) 대포알.</summary>
    public Piece Current { get; private set; }
    /// <summary>현재 조준 각도(도, 수평 기준 반시계).</summary>
    public float AimAngle { get; private set; } = 60f;
    public Vector2 AimDirection => new Vector2(Mathf.Cos(AimAngle * Mathf.Deg2Rad), Mathf.Sin(AimAngle * Mathf.Deg2Rad));
    public Vector2 MuzzlePos => GameConfig.CannonPos + AimDirection * GameConfig.BarrelLength;

    GameManager game;
    PieceSpawner spawner;
    GameInput input;
    Camera cam;
    Transform barrel;
    SpriteRenderer nextPreview;
    SpriteRenderer[] dots;
    float cooldown;

    public void Init(GameManager owner, PieceSpawner pieceSpawner, GameInput gameInput, Sprite circle)
    {
        game = owner;
        spawner = pieceSpawner;
        input = gameInput;
        cam = Camera.main;
        transform.position = GameConfig.CannonPos;

        BuildBody(circle);
        BuildTrajectory(circle);

        var go = new GameObject("NextPreview");
        go.transform.SetParent(transform, false);
        go.transform.position = GameConfig.NextPreviewPos;
        nextPreview = go.AddComponent<SpriteRenderer>();
        nextPreview.sprite = circle;

        NextTier = RollTier();
        Load();
        ApplyAim();
    }

    void BuildBody(Sprite circle)
    {
        var baseGo = new GameObject("Base");
        baseGo.transform.SetParent(transform, false);
        baseGo.transform.localScale = Vector3.one * (GameConfig.CannonBaseRadius * 2f);
        var baseSr = baseGo.AddComponent<SpriteRenderer>();
        baseSr.sprite = circle;
        baseSr.color = GameConfig.CannonColor;
        baseSr.sortingOrder = 0;

        // 포신: 왼쪽 끝을 피벗으로 하는 1x1 사각형을 길이·두께로 늘려 회전시킨다.
        var tex = new Texture2D(4, 4) { filterMode = FilterMode.Point };
        var white = new Color32[16];
        for (int i = 0; i < white.Length; i++) white[i] = new Color32(255, 255, 255, 255);
        tex.SetPixels32(white);
        tex.Apply();
        var square = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0f, 0.5f), 4f);

        var barrelGo = new GameObject("Barrel");
        barrelGo.transform.SetParent(transform, false);
        barrelGo.transform.localScale = new Vector3(GameConfig.BarrelLength, GameConfig.BarrelWidth, 1f);
        var barrelSr = barrelGo.AddComponent<SpriteRenderer>();
        barrelSr.sprite = square;
        barrelSr.color = GameConfig.CannonColor;
        barrelSr.sortingOrder = 0;
        barrel = barrelGo.transform;
    }

    void BuildTrajectory(Sprite circle)
    {
        var root = new GameObject("Trajectory").transform;
        root.SetParent(transform, false);
        dots = new SpriteRenderer[GameConfig.TrajectoryDots];
        for (int i = 0; i < dots.Length; i++)
        {
            var go = new GameObject("Dot");
            go.transform.SetParent(root, false);
            go.transform.localScale = Vector3.one * GameConfig.TrajectoryDotSize;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = circle;
            sr.color = GameConfig.TrajectoryColor;
            sr.sortingOrder = 60;
            dots[i] = sr;
        }
    }

    static int RollTier() => Random.Range(0, PieceTiers.DroppableCount);

    void Load()
    {
        int tier = NextTier;
        NextTier = RollTier();
        Current = spawner.Spawn(tier, MuzzlePos, released: false);
        UpdatePreview();
    }

    void UpdatePreview()
    {
        PieceTiers.ApplyLook(nextPreview, NextTier);
        nextPreview.transform.localScale = Vector3.one * (PieceTiers.Get(NextTier).Radius * 2f);
    }

    /// <summary>현재 각도의 발사 속도. 최고점이 LaunchApexY가 되도록 세기를 정한다(방향은 포신 그대로).</summary>
    public Vector2 LaunchVelocity
    {
        get
        {
            float g = -Physics2D.gravity.y;
            float vy = Mathf.Sqrt(2f * g * Mathf.Max(0.01f, GameConfig.LaunchApexY - MuzzlePos.y));
            return AimDirection * (vy / AimDirection.y);
        }
    }

    /// <summary>
    /// 포구에서 발사했을 때 t초 뒤 위치. 물리 엔진과 같은 방식(속도에 중력을 먼저 더하고 위치를 옮김)으로
    /// 고정 스텝 n = t / fixedDeltaTime번 적분한 값이라 실제 비행과 점선이 맞는다.
    /// </summary>
    public Vector2 PredictAt(float t)
    {
        float dt = Time.fixedDeltaTime;
        float n = t / dt;
        return MuzzlePos + LaunchVelocity * t + Physics2D.gravity * (dt * dt * n * (n + 1f) * 0.5f);
    }

    void Update()
    {
        if (!game.IsPlaying)
        {
            SetDotsVisible(false);
            return;
        }

        if (cam != null)
        {
            Vector2 screen = input.Point.ReadValue<Vector2>();
            Vector2 world = cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -cam.transform.position.z));
            AimAt(world);
        }

        if (cooldown > 0f)
        {
            cooldown -= Time.deltaTime;
            if (cooldown <= 0f) Load();
            return;
        }

        if (Current != null && input.Drop.WasPressedThisFrame())
            Fire();
    }

    /// <summary>대포가 world 지점을 향하게 한다. 각도는 AimMinAngle~AimMaxAngle로 제한.</summary>
    public void AimAt(Vector2 world)
    {
        Vector2 d = world - GameConfig.CannonPos;
        float angle = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
        if (angle < -90f) angle = GameConfig.AimMaxAngle; // 왼쪽 아래를 가리키면 가장 높이 든다
        SetAngle(angle);
    }

    public void SetAngle(float degrees)
    {
        AimAngle = Mathf.Clamp(degrees, GameConfig.AimMinAngle, GameConfig.AimMaxAngle);
        ApplyAim();
    }

    void ApplyAim()
    {
        if (barrel != null) barrel.localRotation = Quaternion.Euler(0f, 0f, AimAngle);
        if (Current != null) Current.transform.position = MuzzlePos;
        UpdateTrajectory();
    }

    void UpdateTrajectory()
    {
        if (dots == null) return;
        for (int i = 0; i < dots.Length; i++)
        {
            Vector2 p = PredictAt((i + 1) * GameConfig.TrajectoryDotSpacing);
            bool visible = game.IsPlaying && p.y > GameConfig.FloorY;
            dots[i].enabled = visible;
            if (visible) dots[i].transform.position = p;
        }
    }

    void SetDotsVisible(bool visible)
    {
        if (dots == null) return;
        foreach (var d in dots) if (d.enabled != visible) d.enabled = visible;
    }

    /// <summary>장전된 대포알을 현재 각도로 발사한다. 쿨다운 중이거나 게임오버면 무시.</summary>
    public void Fire()
    {
        if (!game.IsPlaying || Current == null || cooldown > 0f) return;
        Current.transform.position = MuzzlePos;
        Current.Release();
        Current.Body.linearVelocity = LaunchVelocity;
        Current = null;
        cooldown = GameConfig.DropCooldown;
    }
}
