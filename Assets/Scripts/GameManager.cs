using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    [Header("Hero Generation")]
    public GameObject mainHeroPrefab;

    [Header("Enemy Generation")]
    public List<GameObject> enemyTypes = new();
    public Transform enemiesParent;

    [Min(0)]
    public int amountOfEnemiesToGenerate = 10;

    [HideInInspector]
    public List<GameObject> enemiesInGame = new();

    [HideInInspector]
    public int enemyCounter;

    [Header("Item Generation")]
    public List<GameObject> chest = new();

    [Min(0)]
    public int amountOfItemsToGenerate = 5;

    [Header("Spawn Placement")]
    [Min(0f)]
    public float spawnRadius = 5f;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    public void ResetGeneratedContent()
    {
        // heroes.Clear();
        enemiesInGame.Clear();
        enemyCounter = 0;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
}