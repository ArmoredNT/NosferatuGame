using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rifle : RangedWeapon
{
    [SerializeField] private float range = 100f;
    [SerializeField] private float bulletRadius = 1f;

    [SerializeField] private LayerMask obstacleLayers;
    [SerializeField] private LayerMask targetLayers;

    [SerializeField] private Transform firePoint;

    [SerializeField] private bool drawDebug = true;
    [SerializeField] private float debugDrawTime = 1f;

    public override void Attack()
    {
        if (_currentAmmo > 0 && _canAttack && !_isReloading)
        {
            _currentAmmo--;
            StartCoroutine(CoolDown());
            Shoot();
            base.Attack();
            ammoUI?.SubtractAmmo(1);
        }

        if (_currentAmmo <= 0 && !_isReloading)
        {
            ReloadGun();
        }
    }

    public override void Equip()
    {
        _isReloading = false;

        if (_currentAmmo <= 0)
        {
            ReloadGun();
        }

        ammoUI.ChangeActiveWeapon(ammoIcon, emptyAmmoIcon, weaponIcon, maxAmmo, _currentAmmo);
    }

    private void Shoot()
    {
        CameraFollow.Instance.Shake(0.08f, 6f);

        Vector3 origin = transform.position;
        Vector3 direction = GetShotDirection(origin, firePoint);
        LayerMask hitMask = obstacleLayers | targetLayers;
        float travelDistance = range;

        foreach (RaycastHit hit in Physics.RaycastAll(origin, direction, range, obstacleLayers, QueryTriggerInteraction.Ignore))
        {
            if (FindShotTarget(hit.collider, targetLayers) == null)
                travelDistance = Mathf.Min(travelDistance, hit.distance);
        }

        // The hit radius helps catch enemies. Walls and terrain block the bullet centerline.
        RaycastHit[] hits = bulletRadius > 0f
            ? Physics.SphereCastAll(origin, bulletRadius, direction, travelDistance, hitMask, QueryTriggerInteraction.Ignore)
            : Physics.RaycastAll(origin, direction, travelDistance, hitMask, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        var damagedTargets = new HashSet<IDamagable>();

        foreach (RaycastHit hit in hits)
        {
            if (travelDistance < range && hit.distance > 0f &&
                Vector3.Dot(hit.point - origin, direction) > travelDistance)
                continue;

            IDamagable damageable = FindShotTarget(hit.collider, targetLayers);
            if (damageable == null || !damagedTargets.Add(damageable))
                continue;

            damageable.TakeDamage(damage);
            if (drawDebug)
                Debug.DrawLine(origin, hit.distance > 0f ? hit.point : origin, Color.green, debugDrawTime);
        }

        if (drawDebug && damagedTargets.Count == 0)
            Debug.DrawLine(origin, origin + direction * travelDistance, travelDistance < range ? Color.red : Color.yellow, debugDrawTime);
    }
}
