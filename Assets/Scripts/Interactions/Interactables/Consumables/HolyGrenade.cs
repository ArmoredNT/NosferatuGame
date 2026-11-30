using System.Collections.Generic;
using UnityEngine;

public class HolyGrenade : Throwable
{
    [SerializeField, Min(1)] private int damage = 75;
    [SerializeField, Min(0.1f)] private float blastRadius = 5f;
    [SerializeField] private LayerMask enemyLayers = 1 << 7;
    [SerializeField] private Material radiusMaterial;

    public override void Explode()
    {
        var damaged = new HashSet<IDamagable>();
        foreach (var hit in Physics.OverlapSphere(transform.position, blastRadius, enemyLayers, QueryTriggerInteraction.Collide))
        {
            var target = hit.GetComponentInParent<IDamagable>();
            if (target != null && !(target is Player) && damaged.Add(target))
                target.TakeDamage(damage);
        }

        ConsumableRadiusEffect.Show(transform.position, blastRadius, radiusMaterial, 0.5f);
    }
}
