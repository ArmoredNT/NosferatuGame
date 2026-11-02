using UnityEngine;

public abstract class Consumable : Interactables
{
    protected Inventory _inventory;
    private bool consumed;

    public bool IsStored => _inventory != null && !consumed;
    
    public override void Interact(GameObject origin)
    {
        if (!consumed && !IsStored && origin.TryGetComponent(out Inventory inventory))
            inventory.AddItem(this);
    }

    public void StoreIn(Inventory inventory)
    {
        _inventory = inventory;
        DisableInteractText();
        foreach (var itemCollider in GetComponentsInChildren<Collider>(true))
            itemCollider.enabled = false;
        if (TryGetComponent<Rigidbody>(out var body))
        {
            body.isKinematic = true;
            body.useGravity = false;
        }
        transform.SetParent(inventory.transform, true);
        gameObject.layer = LayerMask.NameToLayer("Default");
        gameObject.SetActive(false);
    }

    protected bool TryConsume(out Inventory owner)
    {
        owner = _inventory;
        if (!IsStored || Time.timeScale <= 0f)
            return false;

        consumed = true;
        owner.RemoveItem(this);
        if (StatsManager.Instance != null)
            StatsManager.Instance.consumablesUsed++;
        return true;
    }
    
    public abstract void Activate();
}
