
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

//using Random = Unity.Mathematics.Random;

public class WaveManager : Singleton<WaveManager>
{
    [Serializable]
    public class EnemySpawnData
    {
        public GameObject enemyPrefab;
        [Min(0)] public float weight = 1f;
    }

    [Serializable]
    public class Wave
    {
        public int enemyCount = 10;
        public float spawnInterval = 1f;

        [Header("Random Enemies")]
        public List<EnemySpawnData> enemies = new();

        [Header("Special Enemy")]
        public GameObject specialEnemy;
        [Range(0f, 100f)]
        public float specialSpawnThreshold = 50f;
    }

    [Header("Wave Settings")]
    [SerializeField] private List<Wave> waves = new();
    [SerializeField] private float timeBetweenWaves = 5f;
    [SerializeField] private GameObject target = null;

    private int currentWaveIndex = -1;
    private int enemiesAlive;
    private int enemiesSpawned;
    private bool specialEnemySpawned;
    private bool isSpawning;
    private bool waveActive;

    public int EnemiesAlive => enemiesAlive;
    public int CurrentWave => currentWaveIndex + 1;
    
    [Header("Spawn Settings")]
    [SerializeField] private List<Transform> spawnPoints = new();
    [SerializeField] private float spawnRadiusMin = 18f;
    [SerializeField] private float spawnRadiusMax = 28f;

    private void Start()
    {
        StartNextWave();
    }

    public void StartNextWave()
    {
        if (waveActive || currentWaveIndex + 1 >= waves.Count)
            return;

        currentWaveIndex++;
        StartCoroutine(SpawnWave(waves[currentWaveIndex]));
    }

    private IEnumerator SpawnWave(Wave wave)
    {
        waveActive = true;
        isSpawning = true;

        enemiesAlive = 0;
        enemiesSpawned = 0;
        specialEnemySpawned = false;

        int count = Mathf.Max(0, wave.enemyCount);

        for (int i = 0; i < count; i++)
        {
            GameObject enemy = GetRandomEnemy(wave.enemies);

            if (enemy != null)
            {
                enemiesAlive++;
                enemiesSpawned++;

                SpawnEnemy(enemy);
            }

            yield return new WaitForSeconds(
                Mathf.Max(0f, wave.spawnInterval)
            );
        }

        isSpawning = false;
        CheckWaveProgress();
    }

    private GameObject GetRandomEnemy(List<EnemySpawnData> enemies)
    {
        float totalWeight = 0f;

        foreach (var enemy in enemies)
        {
            if (enemy.enemyPrefab != null && enemy.weight > 0f)
                totalWeight += enemy.weight;
        }

        if (totalWeight <= 0f)
            return null;

        float randomValue = UnityEngine.Random.Range(0f, totalWeight);

        foreach (var enemy in enemies)
        {
            if (enemy.enemyPrefab == null || enemy.weight <= 0f)
                continue;

            randomValue -= enemy.weight;

            if (randomValue <= 0f)
                return enemy.enemyPrefab;
        }

        return null;
    }

    private void SpawnEnemy(GameObject enemyPrefab)
    {
        if (TryFindSpawnPoint(out Vector3 spawnPos))
        {
            Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        }
    }
    
    private bool TryFindSpawnPoint(out Vector3 result)
    {
        for (int i = 0; i < 12; i++)
        {
            Vector2 circle = Random.insideUnitCircle.normalized * Random.Range(spawnRadiusMin, spawnRadiusMax);
            Vector3 raw = spawnPoints[Random.Range(0, spawnPoints.Count)].position + new Vector3(circle.x, 0f, circle.y);

            if (NavMesh.SamplePosition(raw, out NavMeshHit hit, 3f, NavMesh.AllAreas))
            {
                result = hit.position;
                return true;
            }
        }

        result = default;
        return false;
    }

    public void EnemyDied()
    {
        if (!waveActive || enemiesAlive <= 0)
            return;

        enemiesAlive--;

        CheckWaveProgress();
    }

    private void CheckWaveProgress()
    {
        if (!waveActive || isSpawning)
            return;

        Wave wave = waves[currentWaveIndex];

        float remainingPercentage = enemiesSpawned > 0
            ? (float)enemiesAlive / enemiesSpawned * 100f
            : 0f;

        if (!specialEnemySpawned &&
            wave.specialEnemy != null &&
            remainingPercentage <= wave.specialSpawnThreshold)
        {
            specialEnemySpawned = true;
            enemiesAlive++;

            SpawnEnemy(wave.specialEnemy);
        }

        if (enemiesAlive <= 0)
        {
            waveActive = false;
            StartCoroutine(NextWaveDelay());
        }
    }

    private IEnumerator NextWaveDelay()
    {
        yield return new WaitForSeconds(timeBetweenWaves);
        StartNextWave();
    }
}
