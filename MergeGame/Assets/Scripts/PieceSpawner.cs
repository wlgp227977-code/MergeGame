using System.Collections.Generic;
using UnityEngine;

/// <summary>조각 프리팹을 만들고, 판 위에 살아 있는 조각 목록을 관리한다.</summary>
public class PieceSpawner
{
    readonly GameManager game;
    readonly Piece prefab;
    readonly Transform root;
    readonly List<Piece> pieces = new List<Piece>();
    int nextId = 1;

    public IReadOnlyList<Piece> Pieces => pieces;

    /// <summary>토대 밖으로 떨어진 블록을 지우기 직전에 알린다 (등급).</summary>
    public event System.Action<int> FellOff;

    public PieceSpawner(GameManager owner, Piece piecePrefab)
    {
        game = owner;
        prefab = piecePrefab;
        root = new GameObject("Pieces").transform;
    }

    /// <summary>블록을 만든다. 생성 순서대로 고유 ID(1부터)를 붙인다.</summary>
    public Piece Spawn(int tier, Vector2 position, float rotation = 0f, bool released = true)
    {
        var data = PieceTiers.Get(tier);
        var piece = Object.Instantiate(data.prefab != null ? data.prefab : prefab, position, Quaternion.Euler(0f, 0f, rotation), root);
        piece.name = $"Block_{data.materialName}";
        piece.Init(game, nextId++, tier, released);
        pieces.Add(piece);
        return piece;
    }

    /// <summary>목록에서 빼고 오브젝트를 파괴한다.</summary>
    public void Despawn(Piece piece)
    {
        pieces.Remove(piece);
        Object.Destroy(piece.gameObject);
    }

    /// <summary>외부에서 파괴된 조각을 목록에서 정리한다.</summary>
    public void RemoveMissing() => pieces.RemoveAll(p => p == null);

    /// <summary>토대 밖으로 떨어져 화면 아래(OutOfBoundsY)로 내려간 블록을 지운다.</summary>
    public void DespawnOutOfBounds()
    {
        for (int i = pieces.Count - 1; i >= 0; i--)
        {
            var p = pieces[i];
            if (p == null || !p.IsReleased || p.transform.position.y >= GameConfig.OutOfBoundsY) continue;
            FellOff?.Invoke(p.Tier);
            Despawn(p);
        }
    }
}
