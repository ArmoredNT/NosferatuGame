using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealingSanctuary : Consumable
{
    [SerializeField, Min(0.1f)] private float healingRadius = 4f;
    [SerializeField, Min(1)] private int healingPerTick = 5;
    [SerializeField] private LayerMask playerLayers = 1 << 8;
    [SerializeField] private LayerMask groundLayers = ~((1 << 5) | (1 << 6) | (1 << 7) | (1 << 8));
    [SerializeField] private Material radiusMaterial;

    private const float Duration = 10f;

    public override void Activate()
    {
        if (!TryConsume(out var owner))
            return;

        Vector3 position = owner.transform.position;
        Vector3 normal = Vector3.up;
        var hits = Physics.RaycastAll(position + Vector3.up * 2f, Vector3.down, 10f, groundLayers, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        foreach (var hit in hits)
        {
            if (hit.transform.IsChildOf(owner.transform))
                continue;
            position = hit.point + hit.normal * 0.05f;
            normal = hit.normal;
            break;
        }

        transform.SetParent(null, true);
        transform.SetPositionAndRotation(position, Quaternion.FromToRotation(Vector3.up, normal));
        gameObject.SetActive(true);
        ConsumableRadiusEffect.Show(position, healingRadius, radiusMaterial, Duration);
        StartCoroutine(HealArea());
    }

    private IEnumerator HealArea()
    {
        float endTime = Time.time + Duration;
        float nextTick = Time.time;
        while (Time.time < endTime)
        {
            if (Time.time >= nextTick)
            {
                var healed = new HashSet<Player>();
                foreach (var hit in Physics.OverlapSphere(transform.position, healingRadius, playerLayers, QueryTriggerInteraction.Collide))
                {
                    var player = hit.GetComponentInParent<Player>();
                    if (player != null && healed.Add(player))
                        player.HealDamage(healingPerTick);
                }
                nextTick = Time.time + 1f;
            }
            yield return null;
        }
        Destroy(gameObject);
    }
}
