using UnityEngine;

public class PoisonStatus : MonoBehaviour
{
    private Player player;
    private int damagePerTick;
    private float tickInterval;
    private float expiresAt;
    private float nextTick;

    public static void Apply(Player target, int damage, float duration, float interval)
    {
        if (target == null || damage <= 0 || duration <= 0f || Time.timeScale <= 0f)
            return;

        if (!target.TryGetComponent<PoisonStatus>(out var poison))
            poison = target.gameObject.AddComponent<PoisonStatus>();

        bool active = poison.player != null && poison.expiresAt > Time.time;
        poison.player = target;
        poison.damagePerTick = active ? Mathf.Max(poison.damagePerTick, damage) : damage;
        poison.tickInterval = active ? Mathf.Min(poison.tickInterval, Mathf.Max(0.1f, interval)) : Mathf.Max(0.1f, interval);
        poison.expiresAt = Mathf.Max(poison.expiresAt, Time.time + duration);
        if (!active)
            poison.nextTick = Time.time + poison.tickInterval;
        poison.enabled = true;
    }

    private void Update()
    {
        if (Time.timeScale <= 0f)
            return;

        if (player != null && Time.time >= nextTick && nextTick <= expiresAt)
        {
            nextTick += tickInterval;
            player.TakeDamage(damagePerTick);
        }

        if (Time.time >= expiresAt && nextTick > expiresAt)
            enabled = false;
    }
}
