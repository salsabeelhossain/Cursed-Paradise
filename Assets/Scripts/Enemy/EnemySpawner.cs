using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float minTimeSpawn;
    public float maxTimeSpawn;
    public float timeUntilSpawn;

    public int maxAliveAtOnce;
    public int totalSpawnLimit;

    private List<GameObject> aliveEnemies = new List<GameObject>();
    private int totalSpawned;

    public bool IsDone
    {
        get
        {
            aliveEnemies.RemoveAll(e => e == null);
            return totalSpawnLimit > 0
                && totalSpawned >= totalSpawnLimit
                && aliveEnemies.Count == 0;
        }
    }

    void Awake()
    {
        SetTimeUntilSpawn();
    }

    void Update()
    {
        aliveEnemies.RemoveAll(e => e == null);

        if (totalSpawnLimit > 0 && totalSpawned >= totalSpawnLimit) return;
        if (aliveEnemies.Count >= maxAliveAtOnce) return;

        timeUntilSpawn -= Time.deltaTime;

        if (timeUntilSpawn <= 0)
        {
            GameObject enemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
            aliveEnemies.Add(enemy);
            totalSpawned++;
            SetTimeUntilSpawn();
        }
    }

    private void SetTimeUntilSpawn()
    {
        timeUntilSpawn = Random.Range(minTimeSpawn, maxTimeSpawn);
    }
}