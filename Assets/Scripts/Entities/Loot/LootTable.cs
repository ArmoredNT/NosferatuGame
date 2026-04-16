using UnityEngine;

[CreateAssetMenu(fileName = "NewLootTable", menuName = "Loot/Loot Table")]
public class LootTable : ScriptableObject
{
    [System.Serializable]
    public class LootEntry
    {
        public ItemData item;
        [Range(0f, 100f)] public float dropChance = 25f;
        public int minAmount = 1;
        public int maxAmount = 1;
    }

    public LootEntry[] entries;

    public LootResult[] RollLoot()
    {
        if (entries == null || entries.Length == 0)
            return new LootResult[0];

        System.Collections.Generic.List<LootResult> results = new System.Collections.Generic.List<LootResult>();

        foreach (LootEntry entry in entries)
        {
            if (entry.item == null || entry.item.itemPrefab == null)
                continue;

            if (entry.minAmount > entry.maxAmount)
                continue;

            float roll = Random.Range(0f, 100f);
            if (roll <= entry.dropChance)
            {
                int amount = Random.Range(entry.minAmount, entry.maxAmount + 1);
                if (amount > 0)
                {
                    results.Add(new LootResult(entry.item, amount));
                }
            }
        }

        return results.ToArray();
    }
}

[System.Serializable]
public struct LootResult
{
    public ItemData item;
    public int amount;

    public LootResult(ItemData item, int amount)
    {
        this.item = item;
        this.amount = amount;
    }
}