using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class SpawnDirector : MonoBehaviour
{
    [System.Serializable]
    public class SpawnEntry
    {
        public EnemyData data;
        public float weight = 1f;
        public int cost = 1;
    }

    [SerializeField] private Transform player;
    [SerializeField] private List<SpawnEntry> entries = new();
    [SerializeField] private List<Transform> spawnPoints = new();
    [SerializeField] private float budgetPerSecond = 1.5f;
    [SerializeField] private float spawnRadiusMin = 18f;
    [SerializeField] private float spawnRadiusMax = 28f;
    [SerializeField] private int maxAlive = 150;

    private float budget;

    private void Update()
    {
        budget += budgetPerSecond * Time.deltaTime;

        while (budget >= 1f && EnemyPool.Instance.ActiveCount < maxAlive)
        {
            SpawnEntry entry = PickEntry();
            if (entry == null || budget < entry.cost)
                break;

            if (TryFindSpawnPoint(out Vector3 spawnPos))
            {
                EnemyBase enemy = EnemyPool.Instance.Get(entry.data, spawnPos + new Vector3(0, 1, 0), Quaternion.identity);
                enemy.Initialize(player);
                budget -= entry.cost;
                enemy.gameObject.SetActive(false);
                enemy.gameObject.SetActive(true);
            }
            else
            {
                break;
            }
        }
    }

    private SpawnEntry PickEntry()
    {
        float total = 0f;
        foreach (var e in entries) total += e.weight;

        float roll = Random.value * total;
        float sum = 0f;

        foreach (var e in entries)
        {
            sum += e.weight;
            if (roll <= sum) return e;
        }

        return entries.Count > 0 ? entries[0] : null;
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
}