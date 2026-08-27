using UnityEngine;

public class HealthPickUp : Consumable
{
    [SerializeField] int amountHealed = 10;

    public override void Activate()
    {
        _inventory._player.HealDamage(amountHealed);
    }
}
