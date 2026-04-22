using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class MeleeTest : MeleeWeapon
{ 
    [SerializeField] private Vector3 boxHalfExtents = new Vector3(0.5f, 0.5f, 0.5f);
    [SerializeField] private float forwardOffset = 2f;
    [SerializeField] private LayerMask targetLayer;
    [SerializeField] private LayerMask blockingLayer;
    
    private readonly Collider[] overlapBuffer = new Collider[20];
    
    private readonly GameObject[] hitObjects = new GameObject[20];
    private readonly IDamagable[] hitInterfaces = new IDamagable[20];

    private int hitCount;

    public override void ReloadGun()
    {
    }

    public override void Attack()
    {
        if (_canAttack)
        {
            StartCoroutine(CoolDown());
            base.Attack();
            Vector3 center = transform.position + transform.forward * forwardOffset;
            Quaternion orientation = transform.rotation;

            hitCount = Physics.OverlapBoxNonAlloc(
                center,
                boxHalfExtents,
                overlapBuffer,
                orientation,
                targetLayer
            );

            for (int i = 0; i < hitCount; i++)
            {
                Collider col = overlapBuffer[i];
                GameObject go = col.gameObject;

                hitObjects[i] = go;
                
                Vector3 targetPosition = go.transform.position;

                Vector3 direction = targetPosition - transform.position;
                float distance = direction.magnitude;

                direction.Normalize();
                
                if (Physics.Raycast(transform.position, direction, out RaycastHit hit, distance, blockingLayer))
                {
                    Debug.Log("Blocked by: " + hit.collider.name);
                    continue;
                }


                if (go.TryGetComponent(out IDamagable idamagable))
                {
                    hitInterfaces[i] = idamagable;
                    idamagable.TakeDamage(damage);
                }
                else
                {
                    hitInterfaces[i] = null;
                }
            }
        
            for (int i = hitCount; i < overlapBuffer.Length; i++)
            {
                hitObjects[i] = null;
                hitInterfaces[i] = null;
            }
        }
    }

    public override void Equip()
    {
        ammoUI.ChangeActiveWeapon(ammoIcon, emptyAmmoIcon, weaponIcon, 1, 1);
        _canAttack = true;
    }

    public int HitCount => hitCount;

    public GameObject GetHitObject(int index)
    {
        if (index < 0 || index >= hitCount)
            return null;

        return hitObjects[index];
    }

    public IDamagable GetHitInterface(int index)
    {
        if (index < 0 || index >= hitCount)
            return null;

        return hitInterfaces[index];
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;

        Vector3 center = transform.position + transform.forward * forwardOffset;
        Gizmos.matrix = Matrix4x4.TRS(center, transform.rotation, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, boxHalfExtents * 2f);
    }
}
