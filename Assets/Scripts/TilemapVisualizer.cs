using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;

public class TilemapVisualizer : MonoBehaviour
{
    [Header("Tilemaps")]
    [SerializeField] private Tilemap floorTilemap;

    [FormerlySerializedAs("wallTimeMap")]
    [SerializeField] private Tilemap wallTilemap;

    [Header("Tiles")]
    [SerializeField] private TileBase floorTile;
    [SerializeField] private TileBase wallTile;

    public void PaintFloorTiles(IEnumerable<Vector2Int> positions)
    {
        PaintTiles(positions, floorTilemap, floorTile);
    }

    public void PaintWallTile(Vector2Int position)
    {
        PaintTile(position, wallTilemap, wallTile);
    }

    public void Clear()
    {
        floorTilemap.ClearAllTiles();
        wallTilemap.ClearAllTiles();
    }

    private static void PaintTiles(
        IEnumerable<Vector2Int> positions,
        Tilemap tilemap,
        TileBase tile
    )
    {
        foreach (Vector2Int position in positions)
        {
            PaintTile(position, tilemap, tile);
        }
    }

    private static void PaintTile(
        Vector2Int position,
        Tilemap tilemap,
        TileBase tile
    )
    {
        tilemap.SetTile(
            new Vector3Int(position.x, position.y, 0),
            tile
        );
    }
}