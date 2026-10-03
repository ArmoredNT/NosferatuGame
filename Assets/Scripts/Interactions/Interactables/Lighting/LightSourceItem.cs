using UnityEngine;

public abstract class LightSourceItem : Interactables
{
    [SerializeField] private bool isLit;
    
    [Header("Fuel")]
    [SerializeField] private bool hasFuel;
    [SerializeField] private float maxFuel;
    float currentFuel;
    
    [Header("Size")]
    [SerializeField] private float lightRadius;    

    void Start()
    {
        currentFuel = maxFuel;
    }

    public override void Interact(GameObject origin)
    {
        gameObject.SetActive(false);
        DisableInteractText();
        if (origin.TryGetComponent(out Inventory inventory))
        {
            inventory.AddItem(this);
        }
        
        gameObject.layer = LayerMask.NameToLayer("Default");
    }

    public void Light(GameObject origin)
    {
        TryLightItem();
    }
    
    void TryLightItem()
    {
        if (hasFuel && !isLit)
            isLit = true;
        else
        {
            isLit = false;
        }
    }

    public void ExtinguishLight()
    {
        isLit = false;
    }
    
    
}
