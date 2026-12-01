using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ShotgunTest : RangedWeapon
{
    [SerializeField] private int pelletCount = 12;
    [SerializeField] private float range = 30f;
    [SerializeField] private Vector3 spreadAngle = new (20, 4, 4);
    
    [SerializeField] private LayerMask obstacleLayers;
    [SerializeField] private LayerMask targetLayers;
    
    [SerializeField] private Transform firePoint;
    
    [SerializeField] private bool drawDebug = true;
    [SerializeField] private float debugDrawTime = 1f;
    
    [SerializeField] private float cameraShakeStrength = 3f;
    [SerializeField] private float cameraShakeDuration = 0.1f;
   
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
        //this.ammoUI = ammoUI;
    }

    void Shoot()
    {
        CameraFollow.Instance.Shake(cameraShakeDuration, cameraShakeStrength);
        // Start the hit check at the grip so a target touching the muzzle can still be hit.
        Vector3 origin = transform.position;
        Vector3 direction = GetShotDirection(origin, firePoint);
        Quaternion aimRotation = Quaternion.LookRotation(direction);
        LayerMask hitMask = obstacleLayers | targetLayers;

        var damageByTarget = new Dictionary<IDamagable, int>();

        for (int i = 0; i < pelletCount; i++)
        {
            Vector3 pelletDirection = i == 0 ? direction : GetSpreadDirection(aimRotation);

            if (Physics.Raycast(origin, pelletDirection, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
            {
                IDamagable damageable = FindShotTarget(hit.collider, targetLayers);
                if (damageable != null)
                {
                    damageByTarget.TryGetValue(damageable, out int accumulatedDamage);
                    damageByTarget[damageable] = accumulatedDamage + damage;

                    if (drawDebug)
                        Debug.DrawLine(origin, hit.point, Color.green, debugDrawTime);
                }
                else
                {
                    if (drawDebug)
                        Debug.DrawLine(origin, hit.point, Color.red, debugDrawTime);
                }
            }
            else
            {
                if (drawDebug)
                    Debug.DrawLine(origin, origin + pelletDirection * range, Color.yellow, debugDrawTime);
            }
        }

        foreach (var hit in damageByTarget)
            hit.Key.TakeDamage(hit.Value);
    }
    
    private Vector3 GetSpreadDirection(Quaternion aimRotation)
    {
        float yaw = Random.Range(-spreadAngle.x, spreadAngle.x);
        float pitch = Random.Range(-spreadAngle.y, spreadAngle.y);
        float roll = Random.Range(-spreadAngle.z, spreadAngle.z);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, roll);
        return aimRotation * rotation * Vector3.forward;
    }
}
