using System;
using System.Collections;
using UnityEngine;

public abstract class Throwable : Consumable
{
    [SerializeField] bool explodeOnTimer;
    [SerializeField] bool explodeOnCollision;
    [SerializeField] bool destroyOnceExploded;
    
    [SerializeField] float timer;
    
    WaitForSeconds _wait;
    
    bool isActive = false;
    bool hasExploded = false;
    
    new void Start()
    {
        base.Start();
        _wait = new WaitForSeconds(timer);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (explodeOnCollision && isActive && !hasExploded)
        {
            Explode();
            hasExploded = true;
            
            if (destroyOnceExploded) Destroy(gameObject);
        }
    }

    protected IEnumerator Timer()
    {
        if (explodeOnTimer && isActive && !hasExploded)
        {
            yield return _wait;
            Explode();
            hasExploded = true;
            
            if (destroyOnceExploded) Destroy(gameObject);
        }
    }
    
    public abstract void Explode();
}
