using System.Collections.Generic;
using UnityEngine;

public class DestroyableProps : MonoBehaviour, IDamagable
{
    [SerializeField] Transform[] destroyablePrefabs;
    
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth;
    private int current;
    private float buckets;

    void Start()
    {
        currentHealth = maxHealth;
        current = 0;

        if (destroyablePrefabs != null)
                buckets = maxHealth / destroyablePrefabs.Length;
    }

    public void TakeDamage(int damage)
    {
        print(buckets);
        currentHealth -= damage;
        float start = maxHealth;
        
        for (int i = 0; i < destroyablePrefabs.Length; i++)
        {
            print(start);
            print(start - buckets);
            
            if (currentHealth < start && currentHealth >= start - buckets)
            {
                destroyablePrefabs[current].gameObject.SetActive(false);
                destroyablePrefabs[i].gameObject.SetActive(true);
                current = i;
            }
            start -= buckets;
        }
        
        if (currentHealth <= 0) 
            Die();
    }

    public void Die()
    {
        this.enabled = false;
        //this.gameObject.SetActive(false);
        //destroyablePrefabs[current].gameObject.SetActive(false);
    }
}
