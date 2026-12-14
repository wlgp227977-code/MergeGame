using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>한 판의 흐름(드롭 → 머지 → 점수 → 게임오버 → 재시작)을 관리한다. 필요한 오브젝트는 런타임에 만든다.</summary>
public class GameManager : MonoBehaviour
{
    public enum State { Playing, GameOver }

    public State CurrentState { get; private set; } = State.Playing;
    public bool IsPlaying => CurrentState == State.Playing;
    public int Score { get; private set; }
    public IReadOnlyList<Piece> Pieces => pieces;
    public Dropper Dropper { get; private set; }

    readonly List<Piece> pieces = new List<Piece>();
    Sprite circleSprite;
    Sprite squareSprite;
    PhysicsMaterial2D material;
    GameInput input;
    Hud hud;
    Transform pieceRoot;

    void Awake()
    {
        circleSprite = CreateCircleSprite(128);
        squareSprite = CreateSquareSprite();
        material = new PhysicsMaterial2D("Piece") { friction = 0.2f, bounciness = 0.05f };

        input = gameObject.AddComponent<GameInput>();

        BuildContainer();
        pieceRoot = new GameObject("Pieces").transform;

        hud = new GameObject("HUD").AddComponent<Hud>();
        hud.Init();

        Dropper = new GameObject("Dropper").AddComponent<Dropper>();
        Dropper.Init(this, input, circleSprite);
    }

    void Update()
    {
        if (input.Restart.WasPressedThisFrame())
        {
            Restart();
            return;
        }

        if (!IsPlaying) return;

        for (int i = pieces.Count - 1; i >= 0; i--)
        {
            var p = pieces[i];
            if (p == null) { pieces.RemoveAt(i); continue; }
            if (p.OverLineTime >= PieceTiers.OverLineLimit)
            {
                SetGameOver();
                break;
            }
        }
    }

    public Piece SpawnPiece(int tier, Vector2 position, bool released = true)
    {
        var go = new GameObject($"Piece_T{tier}");
        go.transform.SetParent(pieceRoot, false);
        go.transform.position = position;
        var piece = go.AddComponent<Piece>();
        piece.Init(this, tier, circleSprite, material, released);
        pieces.Add(piece);
        return piece;
    }

    /// <summary>같은 단계 두 조각을 두 점의 중간에서 한 단계 위 조각 하나로 합친다.</summary>
    public void Merge(Piece a, Piece b)
    {
        if (!IsPlaying || a.IsMerging || b.IsMerging) return;
        if (a.Tier != b.Tier || a.Tier >= PieceTiers.MaxTier) return;

        a.IsMerging = true;
        b.IsMerging = true;

        int nextTier = a.Tier + 1;
        Vector2 mid = (a.Body.position + b.Body.position) * 0.5f;
        Vector2 velocity = (a.Body.linearVelocity + b.Body.linearVelocity) * 0.5f;

        pieces.Remove(a);
        pieces.Remove(b);
        Destroy(a.gameObject);
        Destroy(b.gameObject);

        var merged = SpawnPiece(nextTier, mid);
        merged.Body.linearVelocity = velocity;

        AddScore(PieceTiers.Get(nextTier).Score);
    }

    void AddScore(int amount)
    {
        Score += amount;
        hud.SetScore(Score);
    }

    void SetGameOver()
    {
        CurrentState = State.GameOver;
        hud.ShowGameOver(true);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void BuildContainer()
    {
        var root = new GameObject("Container").transform;
        float hw = PieceTiers.ContainerHalfWidth;
        float t = PieceTiers.WallThickness;
        float height = PieceTiers.WallTopY - PieceTiers.FloorY;
        var wallColor = new Color(0.75f, 0.75f, 0.8f);

        CreateBlock(root, "Floor", new Vector2(0f, PieceTiers.FloorY - t * 0.5f), new Vector2(hw * 2f + t * 2f, t), wallColor, true);
        CreateBlock(root, "WallLeft", new Vector2(-hw - t * 0.5f, PieceTiers.FloorY + height * 0.5f), new Vector2(t, height), wallColor, true);
        CreateBlock(root, "WallRight", new Vector2(hw + t * 0.5f, PieceTiers.FloorY + height * 0.5f), new Vector2(t, height), wallColor, true);
        CreateBlock(root, "Background", new Vector2(0f, PieceTiers.FloorY + height * 0.5f), new Vector2(hw * 2f, height), new Color(0f, 0f, 0f, 0.25f), false, -10);
        CreateBlock(root, "LimitLine", new Vector2(0f, PieceTiers.LimitLineY), new Vector2(hw * 2f, 0.04f), new Color(1f, 0.25f, 0.25f, 0.9f), false, 50);
    }

    void CreateBlock(Transform parent, string name, Vector2 pos, Vector2 size, Color color, bool solid, int order = 0)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(size.x, size.y, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = squareSprite;
        sr.color = color;
        sr.sortingOrder = order;
        if (solid) go.AddComponent<BoxCollider2D>().sharedMaterial = material;
    }

    static Sprite CreateCircleSprite(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        var pixels = new Color32[size * size];
        float r = size * 0.5f;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dx = x + 0.5f - r, dy = y + 0.5f - r;
            float d = Mathf.Sqrt(dx * dx + dy * dy);
            // 가장자리 1px 안티앨리어싱, 안쪽 테두리는 살짝 어둡게
            float alpha = Mathf.Clamp01(r - d);
            byte shade = d > r - 4f ? (byte)200 : (byte)255;
            pixels[y * size + x] = new Color32(shade, shade, shade, (byte)(alpha * 255));
        }
        tex.SetPixels32(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    static Sprite CreateSquareSprite()
    {
        var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
        var pixels = new Color32[16];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(255, 255, 255, 255);
        tex.SetPixels32(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4);
    }
}
