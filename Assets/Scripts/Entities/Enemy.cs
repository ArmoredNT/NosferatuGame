using UnityEngine;

public abstract class Enemy : MonoBehaviour, IDamagable
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth;

    [SerializeField] private bool shouldDropsItems;
    
    [SerializeField] private LootTable lootTable;
    
    [SerializeField] private Transform dropPoint;
    [SerializeField] private float scatterRadius = 1.25f;
    
    private bool hasDropped = false;
    
    void Start()
    {
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0) Die();
    }

    public void Die()
    {
        if (!hasDropped && shouldDropsItems)
        {
            DropLoot();
            
        }
        Destroy(gameObject);
    }
    
    public void DropLoot()
    {
        if (hasDropped) return;
        hasDropped = true;

        if (lootTable == null) return;

        LootResult[] drops = lootTable.RollLoot();
        Vector3 center = dropPoint != null ? dropPoint.position : transform.position;

        foreach (LootResult drop in drops)
        {
            if (drop.item == null || drop.item.itemPrefab == null)
                continue;

            Vector2 offset2D = Random.insideUnitCircle * scatterRadius;
            Vector3 spawnPos = center + new Vector3(offset2D.x, 0f, offset2D.y);

            GameObject spawned = Instantiate(drop.item.itemPrefab, spawnPos, Quaternion.identity);

            WorldItem item = spawned.GetComponent<WorldItem>();
            if (item != null)
            {
                item.Initialize(drop.item, drop.amount);
            }
        }
    }
}
