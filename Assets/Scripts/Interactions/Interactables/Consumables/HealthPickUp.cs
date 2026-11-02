using UnityEngine;

public class HealthPickUp : Consumable
{
    [SerializeField] int amountHealed = 10;

    public override void Activate()
    {
        if (!TryConsume(out var owner))
            return;

        var player = owner.GetComponent<Player>();
        if (player != null)
            player.HealDamage(amountHealed);
        Destroy(gameObject);
    }
}
