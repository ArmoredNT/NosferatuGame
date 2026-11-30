using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class RangedWeapon : Weapon
{
    [SerializeField] List<ParticleSystem> particles;
    [SerializeField] protected int maxAmmo;
    [SerializeField] float reloadTime;
    
    WaitForSeconds wait;
    protected int _currentAmmo;
    protected bool _isReloading;
    
    public override void Start()
    {
        base.Start();
        wait = new WaitForSeconds(reloadTime);
        _currentAmmo = maxAmmo;
    }

    public override void Attack()
    {
        GunshotAudio.Play();
        StatsManager.Instance.shotsFired += 1;
        foreach (var p in particles)
        {
            p.Play();
        }
    }
    
    protected IEnumerator Reload()
    {
        _isReloading = true;
        yield return wait;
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
