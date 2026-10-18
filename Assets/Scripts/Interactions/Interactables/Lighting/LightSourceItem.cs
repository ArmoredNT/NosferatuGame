using UnityEngine;

public abstract class LightSourceItem : Interactables
{
    [SerializeField] private bool isLit;
    
    [Header("Fuel")]
    [SerializeField] private bool hasFuel;
    [SerializeField] private float maxFuel;
    float currentFuel;
    
    [Header("Scan")]
    [SerializeField] private float lightRadius;    
    [SerializeField] private LayerMask targetLayers;
    [SerializeField] private QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide;
    
    private Collider[] _hits;
    
    [SerializeField] private Light light;

    void Start()
    {
        currentFuel = maxFuel;
        hasFuel = true;
        light.gameObject.SetActive(false);
        print("light");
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
        {
            isLit = true;
            light.gameObject.SetActive(true);
        }
        else
        {
            isLit = false;
            
        }
    }

    public void FlipLight()
    {
        if (isLit) ExtinguishLight();
        else TryLightItem();
    }

    public void ExtinguishLight()
    {
        isLit = false;
        light.gameObject.SetActive(false);
    }

    private void LightScan()
    {
        if (hasFuel && isLit)
        {
            
        }
        else if (isLit && !hasFuel)
        {
            ExtinguishLight();
        }
    }

    void Scan()
    {
        int hitCount = Physics.OverlapSphereNonAlloc(
            transform.position,
            lightRadius,
            _hits,
            targetLayers,
            triggerInteraction
        );
        
        IInteractables closest = null;
        float closestDist = float.MaxValue;
        
        for (int i = 0; i < hitCount; i++)
        {
            Collider col = _hits[i];
            if (col == null)
                continue;
            
            if (col.transform.root == transform.root)
                continue;

            GameObject targetObject = col.attachedRigidbody != null
                ? col.attachedRigidbody.gameObject : col.gameObject;
            
            

            if (targetObject.TryGetComponent<IInteractables>(out var target))
            {
                //return target;
                if (Vector3.Distance(transform.position, targetObject.transform.position) < closestDist)
                {
                    closest = target;
                    closestDist = Vector3.Distance(transform.position, targetObject.transform.position);
                }
            }
            
        }
    }
}
