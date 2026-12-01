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
            // Restart the burst while letting smoke from earlier shots fade on its own.
            p.Stop(false, ParticleSystemStopBehavior.StopEmitting);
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

    protected Vector3 GetShotDirection(Vector3 origin, Transform firePoint)
    {
        var movement = GetComponentInParent<Movement>();
        if (movement != null && movement.TryGetAimPoint(out Vector3 aimPoint))
        {
            Vector3 toAimPoint = aimPoint - origin;
            if (toAimPoint.sqrMagnitude > 0.0001f)
                return toAimPoint.normalized;
        }

        if (LookPoint != null)
            return LookPoint.forward;

        return firePoint != null ? firePoint.forward : transform.forward;
    }

    protected static IDamagable FindShotTarget(Collider collider, LayerMask targetLayers)
    {
        var damageable = collider.GetComponentInParent<IDamagable>();
        if (damageable is not Component owner)
            return null;

        int hitLayers = (1 << collider.gameObject.layer) | (1 << owner.gameObject.layer);
        return (hitLayers & targetLayers.value) != 0 ? damageable : null;
    }
}
