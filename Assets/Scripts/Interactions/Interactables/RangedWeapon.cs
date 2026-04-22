using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class RangedWeapon : Weapon
{
    [SerializeField] List<ParticleSystem> particles;
    [SerializeField] protected int maxAmmo;
    [SerializeField] float reloadTime;
    
    WaitForSeconds _wait;
    protected int _currentAmmo;
    protected bool _isReloading;
    
    new void Start()
    {
        base.Start();
        _wait = new WaitForSeconds(reloadTime);
        _currentAmmo = maxAmmo;
    }

    public override void Attack()
    {
        StatsManager.Instance.shotsFired += 1;
        foreach (var p in particles)
        {
            p.Play();
        }
    }
    
    protected IEnumerator Reload()
    {
        _isReloading = true;
        yield return _wait;
        _currentAmmo = maxAmmo;
        ammoUI?.ReloadAmmo();
        _isReloading = false;
    }

    public override void ReloadGun()
    {
        if (!_isReloading) 
            StartCoroutine(Reload());
    }

    public int GetMaxAmmo()
    {
        return maxAmmo;
    }
}
