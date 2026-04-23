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

        Transform shotTransform = firePoint != null ? firePoint : transform;
        Vector3 origin = shotTransform.position;
        Vector3 direction = shotTransform.forward;

        LayerMask hitMask = obstacleLayers | targetLayers;

        RaycastHit[] hits = Physics.SphereCastAll(
            origin,
            bulletRadius,
            direction,
            range,
            hitMask,
            QueryTriggerInteraction.Ignore
        );

        Vector3 endPoint = origin + direction * range;

        if (hits.Length == 0)
        {
            if (drawDebug)
                Debug.DrawLine(origin, endPoint, Color.yellow, debugDrawTime);

            return;
        }

        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        HashSet<IDamagable> damagedTargets = new HashSet<IDamagable>();

        foreach (RaycastHit hit in hits)
        {
            int hitLayerBit = 1 << hit.collider.gameObject.layer;

            if ((targetLayers.value & hitLayerBit) != 0)
            {
                if (hit.collider.TryGetComponent(out IDamagable damageable))
                {
                    if (damagedTargets.Add(damageable))
                    {
                        damageable.TakeDamage(damage);
                    }
                }

                if (drawDebug)
                    Debug.DrawLine(origin, hit.point, Color.green, debugDrawTime);

                continue;
            }

            if ((obstacleLayers.value & hitLayerBit) != 0)
            {
                endPoint = hit.point;

                if (drawDebug)
                    Debug.DrawLine(origin, endPoint, Color.red, debugDrawTime);

                break;
            }
        }

        if (drawDebug && endPoint == origin + direction * range)
        {
            Debug.DrawLine(origin, endPoint, Color.yellow, debugDrawTime);
        }
    }
}