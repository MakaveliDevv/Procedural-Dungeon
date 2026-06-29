using System.Collections.Generic;
using UnityEngine;

public abstract class AbstractDungeonGenerator : MonoBehaviour
{
    [Header("Dungeon")]
    [SerializeField] protected TilemapVisualizer tilemapVisualizer;
    [SerializeField] protected Vector2Int startPosition = Vector2Int.zero;
    [SerializeField] protected List<BoundsInt> roomsList = new();

    [Header("References")]
    public GameManager gameManager;

    private readonly List<GameObject> generatedObjects = new();

    private void Start()
    {
        ResolveGameManager();
    }

    public void GenerateDungeon()
    {
        ResolveGameManager();

        if (tilemapVisualizer == null || gameManager == null)
        {
            Debug.LogError(
                $"{name} cannot generate a dungeon because required references are missing.",
                this
            );
            return;
        }

        ClearPreviousGeneration();
        RunProceduralGeneration();
    }

    protected abstract void RunProceduralGeneration();

    protected void RegisterGeneratedObject(GameObject generatedObject)
    {
        if (generatedObject != null)
        {
            generatedObjects.Add(generatedObject);
        }
    }

    private void ResolveGameManager()
    {
        if (gameManager == null)
        {
            gameManager = GameManager.instance;
        }
    }

    private void ClearPreviousGeneration()
    {
        tilemapVisualizer.Clear();
        roomsList.Clear();

        foreach (GameObject generatedObject in generatedObjects)
        {
            DestroySafely(generatedObject);
        }

        generatedObjects.Clear();

        gameManager.enemiesInGame.Clear();
        gameManager.enemyCounter = 0;
    }

    private static void DestroySafely(GameObject target)
    {
        if (target == null)
        {
            return;
        }

        if (Application.isPlaying)
        {
            Destroy(target);
        }
        else
        {
            DestroyImmediate(target);
        }
    }
}