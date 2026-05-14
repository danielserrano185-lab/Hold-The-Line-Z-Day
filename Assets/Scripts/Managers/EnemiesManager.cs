using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemiesManager : MonoBehaviour
{
    public static EnemiesManager instance;

    public GameObject[] enemyPrefabs;

    public float spawnRate = 2.0f;
    public int maxEnemiesPerLevel = 50;

    private List<GameObject> availableEnemies = new List<GameObject>();

    private Coroutine spawningCoroutine;
    private int enemiesSpawnedThisLevel = 0;
    private int activeEnemies = 0;
    private bool allSpawned = false;

    public float minX = -1f;
    public float maxX = 1f;
    public float minY = -0.8f;
    public float maxY = -0.6f;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetLevel(int newLevel)
    {
        if (spawningCoroutine != null)
        {
            StopCoroutine(spawningCoroutine);
        }

        availableEnemies.Clear();

        foreach (GameObject enemy in enemyPrefabs)
        {
            availableEnemies.Add(enemy);
        }

        enemiesSpawnedThisLevel = 0;

        spawningCoroutine = StartCoroutine(SpawnEnemies());
    }

    public void EnemyDied()
    {
        activeEnemies--;

        if (allSpawned && activeEnemies <= 0)
        {
            Debug.Log("Level Clear! No enemies left.");
            GameManager.instance.OnLevelComplete();
        }
    }

    private IEnumerator SpawnEnemies()
    {
        allSpawned = false;
        activeEnemies = 0;

        while (enemiesSpawnedThisLevel < maxEnemiesPerLevel)
        {
            yield return new WaitForSeconds(spawnRate);

            if (availableEnemies.Count > 0)
            {
                GameObject enemyToSpawn = availableEnemies[Random.Range(0, availableEnemies.Count)];

                float spawnX = Random.Range(minX, maxX);
                float spawnY = Random.Range(minY, maxY);
                Vector3 spawnPosition = new Vector3(spawnX, spawnY, 10);

                GameObject newEnemy = Instantiate(enemyToSpawn, spawnPosition, Quaternion.identity);

                SpriteRenderer sr = newEnemy.GetComponent<SpriteRenderer>();

                if (sr != null)
                {
                    sr.sortingLayerName = "Enemies";
                }
                activeEnemies++;
                enemiesSpawnedThisLevel++;
            }
        }
        allSpawned = true;
    }
}
