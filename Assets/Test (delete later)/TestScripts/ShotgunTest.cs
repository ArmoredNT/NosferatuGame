using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ShotgunTest : RangedWeapon
{
    [SerializeField] private int pelletCount = 12;
    [SerializeField] private float range = 30f;
    [SerializeField] private Vector2 spreadAngle = new (20, 4);
    
    [SerializeField] private LayerMask obstacleLayers;
    [SerializeField] private LayerMask targetLayers;
    
    [SerializeField] private Transform firePoint;
    
    [SerializeField] private bool drawDebug = true;
    [SerializeField] private float debugDrawTime = 1f;
    
    AmmoUI ammoUI;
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
            ammoUI?.ReloadAmmo();
        }
    }

    public override void Equip(AmmoUI ammoUI)
    {
        _isReloading = false;
        ammoUI.ChangeActiveWeapon(ammoIcon, emptyAmmoIcon, maxAmmo);
        this.ammoUI = ammoUI;
    }

    void Shoot()
    {
        CameraFollow.Instance.Shake(0.1f, 10f);
        Transform shotTransform = firePoint != null ? firePoint : transform;
        Vector3 origin = shotTransform.position;
        LayerMask hitMask = obstacleLayers | targetLayers;

        Dictionary<IDamagable, HitData> hitResults = new Dictionary<IDamagable, HitData>();

        for (int i = 0; i < pelletCount; i++)
        {
            Vector3 pelletDirection = GetSpreadDirection(shotTransform, spreadAngle.x, spreadAngle.y);

            if (Physics.Raycast(origin, pelletDirection, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
            {
                int hitLayerBit = 1 << hit.collider.gameObject.layer;

                if ((targetLayers.value & hitLayerBit) != 0)
                {
                    Transform root = hit.collider.transform;

                    if (root.TryGetComponent(out IDamagable damageable))
                    {
                        
                        if (!hitResults.TryGetValue(damageable, out HitData data))
                        {
                            data = new HitData
                            {
                                damageable = damageable,
                                pelletHits = 0,
                                totalDamage = 0,
                                lastHitPoint = hit.point
                            };
                        }

                        print("worked");
                        data.pelletHits++;
                        data.totalDamage += damage;
                        data.lastHitPoint = hit.point;

                        hitResults[damageable] = data;
                    }
                    else
                    {
                        print("no hit");
                    }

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

        foreach (KeyValuePair<IDamagable, HitData> kvp in hitResults)
        {
            HitData data = kvp.Value;
            data.damageable.TakeDamage(data.totalDamage);
        }
    }
    
    private Vector3 GetSpreadDirection(Transform originTransform, float maxSpreadAngle)
    {
        Vector2 circle = Random.insideUnitCircle * maxSpreadAngle;
        Quaternion spreadRotation = Quaternion.Euler(circle.y, circle.x, 0f);
        return (originTransform.rotation * spreadRotation * Vector3.forward).normalized;
    }
    
    private Vector3 GetSpreadDirection(Transform originTransform, float spreadX, float spreadY)
    {
        float yaw = Random.Range(-spreadX, spreadX);  
        float pitch = Random.Range(-spreadY, spreadY); 

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        return (originTransform.rotation * rotation * Vector3.forward).normalized;
    }
    private struct HitData
    {
        public IDamagable damageable;
        public int pelletHits;
        public int totalDamage;
        public Vector3 lastHitPoint;
    }
    
    
}
