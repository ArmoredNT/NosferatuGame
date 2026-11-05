using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class LightSourceItem : Interactables
{
    [SerializeField] private bool isLit;
    
    [Header("Fuel")]
    [SerializeField] private bool hasFuel;
    [SerializeField] private float maxFuel;
    float currentFuel;
    
    [Header("Scan")]
    [SerializeField] private float radius = 8f;
    [SerializeField] private LayerMask targetLayers;
    [SerializeField] private QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide;
    
    [SerializeField] private int maxColliders = 30;
    [SerializeField] private float scanInterval = 0.2f;

    private Collider[] _hits;

    private HashSet<EnemyBaseV2> _previous = new();
    private HashSet<EnemyBaseV2> _currents = new();

    private float _timer;
    
    //[SerializeField] private Light light;
    [SerializeField] private GameObject light;

    void Start()
    {
        currentFuel = maxFuel;
        hasFuel = true;
        light.gameObject.SetActive(false);
        _hits = new Collider[maxColliders];
    }

    void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= scanInterval)
        {
            _timer = 0f;
            if (isLit) Scan();
        }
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

    private void Scan()
    {
        _currents.Clear();
        
        int hitCount = Physics.OverlapSphereNonAlloc(
            transform.position,
            radius,
            _hits,
            targetLayers,
            triggerInteraction
        );

        for (int i = 0; i < hitCount; i++)
        {
            
            Collider col = _hits[i];
            if (col == null)
                continue;
            
            //if (col.transform.root == transform.root)
                //continue;

            GameObject targetObject = col.attachedRigidbody != null ? col.attachedRigidbody.gameObject : col.gameObject;
            
            if (targetObject.TryGetComponent<EnemyBaseV2>(out var target))
            {
                if (!_previous.Contains(target))
                {
                    target.SetIsLit(true);
                }
                
                _currents.Add(target);
                
            }
        }
     
        foreach (var target in _previous)
        {
            
            if (!_currents.Contains(target))
            {
                target.SetIsLit(false);
            }
        }
        
        _previous.Clear();
        
        (_previous, _currents) = (_currents, _previous);
    }
}
