using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class EnemyPool : MonoBehaviour
{
    public static EnemyPool Instance { get; private set; }

    [System.Serializable]
    public class EnemyPrefabEntry
    {
        public EnemyData data;
        public EnemyBase prefab;
        public int defaultCapacity = 32;
        public int maxSize = 256;
    }

    [SerializeField] private List<EnemyPrefabEntry> prefabs = new();

    private readonly Dictionary<EnemyData, ObjectPool<EnemyBase>> pools = new();
    private readonly HashSet<EnemyBase> activeEnemies = new();

    public int ActiveCount => activeEnemies.Count;

    private void Awake()
    {
        Instance = this;
        
        foreach (var entry in prefabs)
        {
            EnemyBase prefab = entry.prefab;

            pools[entry.data] = new ObjectPool<EnemyBase>(
                createFunc: () =>
                {
                    EnemyBase e = Instantiate(prefab, transform);
                    e.gameObject.SetActive(false);
                    return e;
                },
                actionOnGet: e =>
                {
                    e.gameObject.SetActive(true);
                    activeEnemies.Add(e);
                },
                actionOnRelease: e =>
                {
                    e.gameObject.SetActive(false);
                    activeEnemies.Remove(e);
                },
                actionOnDestroy: e => Destroy(e.gameObject),
                collectionCheck: false,
                defaultCapacity: entry.defaultCapacity,
                maxSize: entry.maxSize
            );
        }
    }

    public EnemyBase Get(EnemyData data, Vector3 position, Quaternion rotation)
    {
        EnemyBase enemy = pools[data].Get();
        enemy.transform.SetPositionAndRotation(position, rotation);
        return enemy;
    }

    public void Release(EnemyBase enemy)
    {
        pools[enemy.Data].Release(enemy);
    }
}