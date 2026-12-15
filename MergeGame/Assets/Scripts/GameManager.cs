using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>한 판의 흐름(드롭 → 머지 → 점수 → 게임오버 → 재시작)을 관리한다. 조각은 Piece 프리팹으로 만든다.</summary>
public class GameManager : MonoBehaviour
{
    public enum State { Playing, GameOver }

    [Tooltip("조각 프리팹 (Assets/Prefabs/Piece.prefab)")]
    [SerializeField] Piece piecePrefab;

    [Tooltip("다음 조각 미리보기에 쓸 원 스프라이트")]
    [SerializeField] Sprite circleSprite;

    public State CurrentState { get; private set; } = State.Playing;
    public bool IsPlaying => CurrentState == State.Playing;
    public int Score { get; private set; }
    public IReadOnlyList<Piece> Pieces => pieces;
    public Dropper Dropper { get; private set; }

    readonly List<Piece> pieces = new List<Piece>();
    GameInput input;
    Hud hud;
    Transform pieceRoot;

    void Awake()
    {
        if (piecePrefab == null || circleSprite == null)
        {
            Debug.LogError("GameManager: piecePrefab/circleSprite가 비어 있습니다. MergeGame > Setup Scene & Prefabs 메뉴로 다시 셋업하세요.", this);
            enabled = false;
            return;
        }

        input = gameObject.AddComponent<GameInput>();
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
        var piece = Instantiate(piecePrefab, position, Quaternion.identity, pieceRoot);
        piece.name = $"Piece_T{tier}";
        piece.Init(this, tier, released);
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
}
