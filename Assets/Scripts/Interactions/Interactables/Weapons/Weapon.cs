using System.Collections;
using UnityEngine;

public abstract class Weapon : Interactables
{
    public Sprite ammoIcon;
    public Sprite emptyAmmoIcon;
    public Sprite weaponIcon;
    
    [SerializeField] protected int damage;
    [SerializeField] float timeBetweenAttacks;
    WaitForSeconds _wait;

    public Transform LookPoint;

    protected bool _canAttack = true;

    protected AmmoUI ammoUI;
    public override void Start()
    {
        _wait = new WaitForSeconds(timeBetweenAttacks);
        base.Start();
    }
    public override void Interact(GameObject origin)
    {
        gameObject.SetActive(false);
        DisableInteractText();
        if (origin.TryGetComponent(out Inventory inventory))
        {
            inventory.AddWeapon(this);
        }
        
        gameObject.layer = LayerMask.NameToLayer("Default");
    }

    protected IEnumerator CoolDown()
    {
        _canAttack = false;
        yield return _wait;
        _canAttack = true;
    }

    public abstract void ReloadGun();
    
    public abstract void Attack();
    
    public abstract void Equip();

    public void SetUIReference(AmmoUI ammoUI)
    {
        this.ammoUI = ammoUI;
    }
}
