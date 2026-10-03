using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class Interaction : MonoBehaviour
{
    [SerializeField] private float radius = 8f;
    [SerializeField] private LayerMask targetLayers;
    [SerializeField] private QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide;
    
    [SerializeField] private int maxColliders = 3;
    [SerializeField] private float scanInterval = 0.2f;
    
    [SerializeField] private float holdTime = 0.5f;

    private float pressTime;
    private bool isPressed;

    private Collider[] _hits;

    private HashSet<IInteractables> _previous = new();
    private HashSet<IInteractables> _currents = new();

    private float _timer;

    private void Awake()
    {
        _hits = new Collider[maxColliders];
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= scanInterval)
        {
            _timer = 0f;
            Scan();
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
            
            if (col.transform.root == transform.root)
                continue;

            GameObject targetObject = col.attachedRigidbody != null
                ? col.attachedRigidbody.gameObject : col.gameObject;
            
            

            if (targetObject.TryGetComponent<IInteractables>(out var target))
            {
                if (!_previous.Contains(target))
                {
                    target.EnableInteractText();
                }
                
                _currents.Add(target);
                
            }
        }
     
        foreach (var target in _previous)
        {
            
            if (!_currents.Contains(target))
            {
                target.DisableInteractText();
            }
        }
        
        _previous.Clear();
        
        (_previous, _currents) = (_currents, _previous);
    }

    private void OnDisable()
    {
        foreach (var target in _currents)
        {
            target.DisableInteractText();
        }
        _currents.Clear();
    }

    private IInteractables PickTarget()
    {
        int hitCount = Physics.OverlapSphereNonAlloc(
            transform.position,
            radius,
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
        return closest;
    }
    
    public void InteractWith()
    {
        IInteractables target = PickTarget();

        //if (_currents.Contains(target)) _currents.Remove(target);
        //if (_previous.Contains(target)) _previous.Remove(target);
        target?.Interact(gameObject);
    }
    
    public void InteractWithHeld()
    {
        //try to light or extinguish a fire
    }

    public void InteractPressed()
    {
        pressTime = Time.time;
        isPressed = true;
    }
    
    public void InteractReleased()
    {
        if (!isPressed)
            return;

        float duration = Time.time - pressTime;

        if (duration >= holdTime)
            InteractWithHeld();
        else
            InteractWith();

        isPressed = false;
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}