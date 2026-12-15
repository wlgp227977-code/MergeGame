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
        var piece = Object.Instantiate(prefab, position, Quaternion.identity, root);
        piece.name = $"Piece_T{tier}";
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

    /// <summary>컨테이너를 빗나가 화면 아래로 떨어진 대포알을 없앤다.</summary>
    public void DespawnOutOfBounds()
    {
        for (int i = pieces.Count - 1; i >= 0; i--)
        {
            var p = pieces[i];
            if (p != null && p.IsReleased && p.transform.position.y < GameConfig.OutOfBoundsY) Despawn(p);
        }
    }

    /// <summary>외부에서 파괴된 조각을 목록에서 정리한다.</summary>
    public void RemoveMissing() => pieces.RemoveAll(p => p == null);
}
