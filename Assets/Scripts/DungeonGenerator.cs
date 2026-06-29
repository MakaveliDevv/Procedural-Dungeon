using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class DungeonGenerator : AbstractDungeonGenerator
{
    [Header("Rooms")]
    [SerializeField, Min(1)] private int minRoomWidth = 10;
    [SerializeField, Min(1)] private int maxRoomWidth = 16;
    [SerializeField, Min(1)] private int minRoomHeight = 10;
    [SerializeField, Min(1)] private int maxRoomHeight = 16;

    [Header("Corridors")]
    [SerializeField, Min(0)] private int corridorLength = 14;
    [SerializeField, Min(0)] private int corridorCount = 5;

    [FormerlySerializedAs("brushSizeX")]
    [SerializeField, Min(1)] private int corridorWidth = 4;

    [FormerlySerializedAs("brushSizeY")]
    [SerializeField, Min(1)] private int corridorHeight = 4;

    [SerializeField, Range(0f, 1f)]
    private float changeDirectionProbability = 0.3f;

    [Header("Spawn Placement")]
    [SerializeField, Min(0f)] private float minDistanceToFirstRoom = 5f;
    [SerializeField, Min(0f)] private float minDistanceToWalls = 2f;

    private void OnValidate()
    {
        minRoomWidth = Mathf.Max(1, minRoomWidth);
        minRoomHeight = Mathf.Max(1, minRoomHeight);
        maxRoomWidth = Mathf.Max(minRoomWidth, maxRoomWidth);
        maxRoomHeight = Mathf.Max(minRoomHeight, maxRoomHeight);
    }

    protected override void RunProceduralGeneration()
    {
        GenerateLayout();
    }

    private void GenerateLayout()
    {
        HashSet<Vector2Int> floorPositions = new();

        HashSet<Vector2Int> initialRoom = CreateRoom(startPosition);

        if (initialRoom.Count == 0)
        {
            Debug.LogWarning("Dungeon generation produced an empty initial room.", this);
            return;
        }

        floorPositions.UnionWith(initialRoom);
        roomsList.Add(CalculateBounds(initialRoom));

        Vector2Int firstRoomCenter = GetRoomCenter(roomsList[0]);
        List<List<Vector2Int>> corridors = CreateCorridors(firstRoomCenter);

        foreach (List<Vector2Int> corridor in corridors)
        {
            floorPositions.UnionWith(WidenCorridor(corridor));
        }

        floorPositions.UnionWith(CreateRooms(corridors));

        tilemapVisualizer.PaintFloorTiles(floorPositions);

        HashSet<Vector2Int> wallPositions =
            WallGenerator.CreateWalls(floorPositions, tilemapVisualizer);

        SpawnDungeonContents(floorPositions, wallPositions, firstRoomCenter);
    }

    private List<List<Vector2Int>> CreateCorridors(Vector2Int start)
    {
        List<List<Vector2Int>> corridors = new();

        Vector2Int currentPosition = start;
        Vector2Int currentDirection =
            Direction2D.GetRandomCardinalDirection();

        for (int i = 0; i < corridorCount; i++)
        {
            if (i > 0 && Random.value < changeDirectionProbability)
            {
                currentDirection =
                    Direction2D.GetRandomPerpendicularDirection(currentDirection);
            }

            List<Vector2Int> corridor =
                GenerationAlgorithms.CreateStraightCorridor(
                    currentPosition,
                    currentDirection,
                    corridorLength
                );

            corridors.Add(corridor);
            currentPosition = corridor[corridor.Count - 1];
        }

        return corridors;
    }

    private HashSet<Vector2Int> WidenCorridor(
        IEnumerable<Vector2Int> corridor
    )
    {
        HashSet<Vector2Int> widenedCorridor = new();

        int left = (corridorWidth - 1) / 2;
        int right = corridorWidth / 2;
        int down = (corridorHeight - 1) / 2;
        int up = corridorHeight / 2;

        foreach (Vector2Int position in corridor)
        {
            for (int x = -left; x <= right; x++)
            {
                for (int y = -down; y <= up; y++)
                {
                    widenedCorridor.Add(
                        position + new Vector2Int(x, y)
                    );
                }
            }
        }

        return widenedCorridor;
    }

    private HashSet<Vector2Int> CreateRooms(
        IEnumerable<List<Vector2Int>> corridors
    )
    {
        HashSet<Vector2Int> roomFloors = new();

        foreach (List<Vector2Int> corridor in corridors)
        {
            if (corridor.Count == 0)
            {
                continue;
            }

            Vector2Int roomPosition = corridor[corridor.Count - 1];

            HashSet<Vector2Int> newRoom = CreateRoom(roomPosition);

            if (newRoom.Count == 0)
            {
                continue;
            }

            BoundsInt newRoomBounds = CalculateBounds(newRoom);

            bool overlapsExistingRoom =
                roomsList.Any(existing => BoundsOverlap(existing, newRoomBounds));

            if (overlapsExistingRoom)
            {
                continue;
            }

            roomFloors.UnionWith(newRoom);
            roomsList.Add(newRoomBounds);
        }

        return roomFloors;
    }

    private HashSet<Vector2Int> CreateRoom(Vector2Int center)
    {
        HashSet<Vector2Int> room = new();

        int width = Random.Range(
            minRoomWidth,
            Mathf.Max(minRoomWidth, maxRoomWidth) + 1
        );
        int height = Random.Range(
            minRoomHeight,
            Mathf.Max(minRoomHeight, maxRoomHeight) + 1
        );

        int left = (width - 1) / 2;
        int right = width / 2;
        int down = (height - 1) / 2;
        int up = height / 2;

        for (int x = -left; x <= right; x++)
        {
            for (int y = -down; y <= up; y++)
            {
                room.Add(center + new Vector2Int(x, y));
            }
        }

        return room;
    }

    private void SpawnDungeonContents(
        HashSet<Vector2Int> floorPositions,
        HashSet<Vector2Int> wallPositions,
        Vector2Int firstRoomCenter
    )
    {
        List<GameObject> enemyPrefabs = gameManager.enemyTypes
            .Where(prefab =>
                prefab != null &&
                prefab.GetComponent<Enemy>() != null)
            .ToList();

        List<GameObject> itemPrefabs = gameManager.chest
            .Where(prefab => prefab != null)
            .ToList();

        int enemyAmount = enemyPrefabs.Count == 0
            ? 0
            : Mathf.Max(0, gameManager.amountOfEnemiesToGenerate);

        int itemAmount = itemPrefabs.Count == 0
            ? 0
            : Mathf.Max(0, gameManager.amountOfItemsToGenerate);

        int requestedAmount = enemyAmount + itemAmount;

        List<Vector2Int> spawnPositions = SelectSpawnPositions(
            floorPositions,
            wallPositions,
            firstRoomCenter,
            requestedAmount
        );

        int spawnIndex = 0;

        for (int i = 0;
             i < enemyAmount && spawnIndex < spawnPositions.Count;
             i++)
        {
            SpawnEnemy(
                spawnPositions[spawnIndex++],
                enemyPrefabs
            );
        }

        for (int i = 0;
             i < itemAmount && spawnIndex < spawnPositions.Count;
             i++)
        {
            SpawnItem(
                spawnPositions[spawnIndex++],
                itemPrefabs
            );
        }

        if (spawnPositions.Count < requestedAmount)
        {
            Debug.LogWarning(
                $"Only {spawnPositions.Count} of {requestedAmount} requested " +
                "spawn positions could be placed.",
                this
            );
        }
    }

    private List<Vector2Int> SelectSpawnPositions(
        HashSet<Vector2Int> floorPositions,
        HashSet<Vector2Int> wallPositions,
        Vector2Int firstRoomCenter,
        int requestedAmount
    )
    {
        float firstRoomDistanceSquared =
            minDistanceToFirstRoom * minDistanceToFirstRoom;

        List<Vector2Int> candidates = floorPositions
            .Where(position =>
                !IsInsideRoom(position, roomsList[0]) &&
                (position - firstRoomCenter).sqrMagnitude >=
                    firstRoomDistanceSquared &&
                IsFarEnoughFromWalls(position, wallPositions))
            .ToList();

        Shuffle(candidates);

        List<Vector2Int> selectedPositions = new();
        float spawnDistanceSquared =
            gameManager.spawnRadius * gameManager.spawnRadius;

        foreach (Vector2Int candidate in candidates)
        {
            bool tooCloseToAnotherSpawn =
                selectedPositions.Any(existing =>
                    (existing - candidate).sqrMagnitude <
                    spawnDistanceSquared);

            if (tooCloseToAnotherSpawn)
            {
                continue;
            }

            selectedPositions.Add(candidate);

            if (selectedPositions.Count >= requestedAmount)
            {
                break;
            }
        }

        return selectedPositions;
    }

    private bool IsFarEnoughFromWalls(
        Vector2Int position,
        IEnumerable<Vector2Int> wallPositions
    )
    {
        float wallDistanceSquared =
            minDistanceToWalls * minDistanceToWalls;

        foreach (Vector2Int wallPosition in wallPositions)
        {
            if ((position - wallPosition).sqrMagnitude <
                wallDistanceSquared)
            {
                return false;
            }
        }

        return true;
    }

    private void SpawnEnemy(
        Vector2Int position,
        IReadOnlyList<GameObject> enemyPrefabs
    )
    {
        GameObject prefab =
            enemyPrefabs[Random.Range(0, enemyPrefabs.Count)];

        GameObject enemyObject = Instantiate(
            prefab,
            ToWorldPosition(position),
            Quaternion.identity,
            gameManager.enemiesParent
        );

        if (!enemyObject.TryGetComponent(
                out Enemy enemyManagement))
        {
            Destroy(enemyObject);
            return;
        }

        // if (enemyManagement.enemyStats != null)
        // {
        //     enemyObject.name = enemyManagement.enemyStats.Name;
        // }

        gameManager.enemiesInGame.Add(enemyObject);
        gameManager.enemyCounter++;

        RegisterGeneratedObject(enemyObject);
    }

    private void SpawnItem(
        Vector2Int position,
        IReadOnlyList<GameObject> itemPrefabs
    )
    {
        GameObject prefab =
            itemPrefabs[Random.Range(0, itemPrefabs.Count)];

        GameObject itemObject = Instantiate(
            prefab,
            ToWorldPosition(position),
            Quaternion.identity
        );

        RegisterGeneratedObject(itemObject);
    }

    // private void SpawnHero(Vector2Int position)
    // {
    //     if (gameManager.mainHeroPrefab == null)
    //     {
    //         Debug.LogWarning("No main hero prefab has been assigned.", this);
    //         return;
    //     }

    //     GameObject heroObject = Instantiate(
    //         gameManager.mainHeroPrefab,
    //         ToWorldPosition(position),
    //         Quaternion.identity
    //     );

    //     heroObject.name = "Main Hero";
    //     RegisterGeneratedObject(heroObject);

    //     if (!heroObject.TryGetComponent(out HeroManager heroManager))
    //     {
    //         Debug.LogError(
    //             "The main hero prefab has no HeroManager component.",
    //             heroObject
    //         );
    //         return;
    //     }

    //     gameManager.heroes.Add(
    //         new DictionaryEntry<GameObject, HeroManager>
    //         {
    //             Key = heroObject,
    //             Value = heroManager
    //         }
    //     );
    // }

    private static Vector3 ToWorldPosition(Vector2Int position)
    {
        return new Vector3(position.x, position.y, 0f);
    }

    private static Vector2Int GetRoomCenter(BoundsInt bounds)
    {
        return new Vector2Int(
            (bounds.xMin + bounds.xMax - 1) / 2,
            (bounds.yMin + bounds.yMax - 1) / 2
        );
    }

    private static BoundsInt CalculateBounds(
        IEnumerable<Vector2Int> positions
    )
    {
        bool hasPosition = false;
        Vector2Int minimum = Vector2Int.zero;
        Vector2Int maximum = Vector2Int.zero;

        foreach (Vector2Int position in positions)
        {
            if (!hasPosition)
            {
                minimum = position;
                maximum = position;
                hasPosition = true;
                continue;
            }

            minimum = Vector2Int.Min(minimum, position);
            maximum = Vector2Int.Max(maximum, position);
        }

        if (!hasPosition)
        {
            return new BoundsInt();
        }

        return new BoundsInt(
            new Vector3Int(minimum.x, minimum.y, 0),
            new Vector3Int(
                maximum.x - minimum.x + 1,
                maximum.y - minimum.y + 1,
                1
            )
        );
    }

    private static bool BoundsOverlap(
        BoundsInt first,
        BoundsInt second
    )
    {
        return first.xMin < second.xMax &&
               first.xMax > second.xMin &&
               first.yMin < second.yMax &&
               first.yMax > second.yMin;
    }

    private static bool IsInsideRoom(
        Vector2Int position,
        BoundsInt room
    )
    {
        return position.x >= room.xMin &&
               position.x < room.xMax &&
               position.y >= room.yMin &&
               position.y < room.yMax;
    }

    private static void Shuffle<T>(IList<T> collection)
    {
        for (int i = collection.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            T value = collection[i];
            collection[i] = collection[randomIndex];
            collection[randomIndex] = value;
        }
    }
}
