using System.Collections.Generic;
using UnityEngine;

public static class WallGenerator
{
    public static HashSet<Vector2Int> CreateWalls(
        HashSet<Vector2Int> floorPositions,
        TilemapVisualizer tilemapVisualizer
    )
    {
        HashSet<Vector2Int> wallPositions = new();

        foreach (Vector2Int floorPosition in floorPositions)
        {
            foreach (Vector2Int direction in Direction2D.CardinalDirections)
            {
                Vector2Int neighbour = floorPosition + direction;

                if (!floorPositions.Contains(neighbour))
                {
                    wallPositions.Add(neighbour);
                }
            }
        }

        foreach (Vector2Int wallPosition in wallPositions)
        {
            tilemapVisualizer.PaintWallTile(wallPosition);
        }

        return wallPositions;
    }
}