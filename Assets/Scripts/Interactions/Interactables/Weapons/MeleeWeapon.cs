using UnityEngine;

public abstract class MeleeWeapon : Weapon
{
    public override void Attack()
    {
        StatsManager.Instance.weaponsSwung += 1;
    }
}
