using UnityEngine;

public abstract class Consumable : Interactables
{
    protected Inventory _inventory;
    
    public override void Interact(GameObject origin)
    {
        gameObject.SetActive(false);
        DisableInteractText();
        if (origin.TryGetComponent(out Inventory inventory))
        {
            inventory.AddItem(this);
            _inventory = inventory;
        }
        
        gameObject.layer = LayerMask.NameToLayer("Default");
    }
    
    public abstract void Activate();
}
