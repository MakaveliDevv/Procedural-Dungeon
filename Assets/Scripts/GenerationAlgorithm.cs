using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public static class GenerationAlgorithms
{
    public static HashSet<Vector2Int> SimpleRandomWalk(
        Vector2Int startPosition,
        int walkLength
    )
    {
        HashSet<Vector2Int> path = new()
        {
            startPosition
        };

        Vector2Int currentPosition = startPosition;

        for (int i = 0; i < walkLength; i++)
        {
            currentPosition += Direction2D.GetRandomCardinalDirection();
            path.Add(currentPosition);
        }

        return path;
    }

    public static List<Vector2Int> CreateStraightCorridor(
        Vector2Int startPosition,
        Vector2Int direction,
        int corridorLength
    )
    {
        List<Vector2Int> corridor = new()
        {
            startPosition
        };

        Vector2Int currentPosition = startPosition;

        for (int i = 0; i < corridorLength; i++)
        {
            currentPosition += direction;
            corridor.Add(currentPosition);
        }

        return corridor;
    }
}

public static class Direction2D
{
    public static readonly Vector2Int[] CardinalDirections =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.right,
        Vector2Int.left
    };

    public static Vector2Int GetRandomCardinalDirection()
    {
        return CardinalDirections[
            Random.Range(0, CardinalDirections.Length)
        ];
    }

    public static Vector2Int GetRandomPerpendicularDirection(
        Vector2Int direction
    )
    {
        if (direction.x != 0)
        {
            return Random.value < 0.5f
                ? Vector2Int.up
                : Vector2Int.down;
        }

        return Random.value < 0.5f
            ? Vector2Int.left
            : Vector2Int.right;
    }
}