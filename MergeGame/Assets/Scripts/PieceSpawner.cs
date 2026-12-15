using System.Collections.Generic;
using UnityEngine;

/// <summary>조각 프리팹을 만들고, 판 위에 살아 있는 조각 목록을 관리한다.</summary>
public class PieceSpawner
{
    readonly GameManager game;
    readonly Piece prefab;
    readonly Transform root;
    readonly List<Piece> pieces = new List<Piece>();

    public IReadOnlyList<Piece> Pieces => pieces;

    public PieceSpawner(GameManager owner, Piece piecePrefab)
    {
        game = owner;
        prefab = piecePrefab;
        root = new GameObject("Pieces").transform;
    }

    public Piece Spawn(int tier, Vector2 position, bool released = true)
    {
        var data = PieceTiers.Get(tier);
        var piece = Object.Instantiate(data.prefab != null ? data.prefab : prefab, position, Quaternion.identity, root);
        piece.name = $"Block_{data.materialName}";
        piece.Init(game, tier, released);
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
}
