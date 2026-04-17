using System.Collections.Generic;
using UnityEngine;

public class EnemySlotManager : MonoBehaviour
{
    public static EnemySlotManager Instance { get; private set; }
    public static bool HasInstance => Instance != null;

    [SerializeField] private int slotCount = 24;

    private readonly Dictionary<EnemyBase, int> enemySlots = new();

    private void Awake()
    {
        Instance = this;
    }

    public Vector3 GetSlotPosition(EnemyBase enemy, Vector3 center, float radius)
    {
        if (!enemySlots.TryGetValue(enemy, out int index))
        {
            index = FindBestFreeSlot(center);
            enemySlots[enemy] = index;
        }

        float angle = (Mathf.PI * 2f / slotCount) * index;
        Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
        return center + offset;
    }

    public void ReleaseSlot(EnemyBase enemy)
    {
        enemySlots.Remove(enemy);
    }

    private int FindBestFreeSlot(Vector3 center)
    {
        for (int i = 0; i < slotCount; i++)
        {
            if (!enemySlots.ContainsValue(i))
                return i;
        }

        return Random.Range(0, slotCount);
    }
}