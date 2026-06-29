using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class RandomWalkDungeonGenerator : AbstractDungeonGenerator
{
    [SerializeField] protected RandomWalkSO randomWalkParameters;

    protected override void RunProceduralGeneration()
    {
        if (randomWalkParameters == null)
        {
            Debug.LogError("No random-walk parameters have been assigned.", this);
            return;
        }

        HashSet<Vector2Int> floorPositions =
            StartRandomWalk(randomWalkParameters, startPosition);

        tilemapVisualizer.PaintFloorTiles(floorPositions);
        WallGenerator.CreateWalls(floorPositions, tilemapVisualizer);
    }

    protected HashSet<Vector2Int> StartRandomWalk(
        RandomWalkSO parameters,
        Vector2Int position
    )
    {
        HashSet<Vector2Int> floorPositions = new();
        Vector2Int currentPosition = position;

        for (int i = 0; i < parameters.iterations; i++)
        {
            floorPositions.UnionWith(
                GenerationAlgorithms.SimpleRandomWalk(
                    currentPosition,
                    parameters.walkLength
                )
            );

            if (parameters.startRandomlyEachIteration && floorPositions.Count > 0)
            {
                currentPosition =
                    floorPositions.ElementAt(Random.Range(0, floorPositions.Count));
            }
        }

        return floorPositions;
    }
}