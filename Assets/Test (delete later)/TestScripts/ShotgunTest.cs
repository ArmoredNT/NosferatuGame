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
        Transform shotTransform = firePoint != null ? firePoint : transform;
        Vector3 origin = shotTransform.position;
        LayerMask hitMask = obstacleLayers | targetLayers;

        Dictionary<IDamagable, HitData> hitResults = new Dictionary<IDamagable, HitData>();

        for (int i = 0; i < pelletCount; i++)
        {
            Vector3 pelletDirection = GetSpreadDirection(LookPoint, spreadAngle.x, spreadAngle.y, spreadAngle.z);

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
                        
                        data.pelletHits++;
                        data.totalDamage += damage;
                        data.lastHitPoint = hit.point;

                        hitResults[damageable] = data;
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
        Vector3 circle = Random.insideUnitCircle * maxSpreadAngle;
        Quaternion spreadRotation = Quaternion.Euler(circle.x, circle.y, circle.z);
        return (originTransform.rotation * spreadRotation * Vector3.forward).normalized;
    }
    
    private Vector3 GetSpreadDirection(Transform originTransform, float spreadX, float spreadY, float spreadZ)
    {
        float yaw = Random.Range(-spreadX, spreadX);  
        float pitch = Random.Range(-spreadY, spreadY); 
        float roll = Random.Range(-spreadZ, spreadZ);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, roll);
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
