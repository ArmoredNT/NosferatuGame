using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public abstract class Throwable : Consumable
{
    [SerializeField] bool explodeOnTimer = true;
    [SerializeField] bool explodeOnCollision;
    [SerializeField] bool destroyOnceExploded = true;
    
    [SerializeField, Min(0.01f)] float timer = 2f;
    [SerializeField, Min(0f)] float throwSpeed = 10f;
    [SerializeField, Min(0.1f)] float maxFlightTime = 1.2f;
    [SerializeField] LayerMask throwTargetLayers = ~((1 << 5) | (1 << 6) | (1 << 7) | (1 << 8));
    [SerializeField, Min(0f)] float groundRollSpeed = 1.5f;
    [SerializeField, Min(0f)] float groundDamping = 4f;

    private Vector3 landingPosition;
    private Vector3 rollDirection;
    private bool hasLanded;
    
    bool isActive = false;
    bool hasExploded = false;
    
    public override void Activate()
    {
        if (_inventory == null || !TryGetLandingPoint(_inventory, out RaycastHit target))
            return;

        if (!TryConsume(out var owner))
            return;

        Vector3 direction = target.point - owner.transform.position;
        direction.y = 0f;
        Vector3 launchOffset = direction.normalized * Mathf.Min(0.8f, direction.magnitude * 0.5f);
        transform.SetParent(null, true);
        transform.position = owner.transform.position + Vector3.up * 1.2f + launchOffset;
        transform.rotation = Quaternion.identity;
        gameObject.SetActive(true);

        var projectileCollider = GetComponent<Collider>();
        landingPosition = target.point;
        if (projectileCollider != null)
        {
            projectileCollider.enabled = true;
            Vector3 extents = projectileCollider.bounds.extents;
            float clearance = Mathf.Abs(target.normal.x) * extents.x
                + Mathf.Abs(target.normal.y) * extents.y
                + Mathf.Abs(target.normal.z) * extents.z;
            landingPosition += target.normal * (clearance + 0.01f);
            foreach (var ownerCollider in owner.GetComponentsInChildren<Collider>(true))
                Physics.IgnoreCollision(projectileCollider, ownerCollider);
        }

        var body = GetComponent<Rigidbody>();
        body.isKinematic = false;
        body.useGravity = true;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.linearDamping = 0f;
        float maxDuration = explodeOnTimer ? Mathf.Min(maxFlightTime, timer - Time.fixedDeltaTime) : maxFlightTime;
        int maxSteps = Mathf.Max(1, Mathf.FloorToInt(maxDuration / Time.fixedDeltaTime));
        float desiredTime = Mathf.Max(0.35f, Vector3.Distance(transform.position, landingPosition) / Mathf.Max(0.1f, throwSpeed));
        int steps = Mathf.Clamp(Mathf.CeilToInt(desiredTime / Time.fixedDeltaTime), 1, maxSteps);
        float flightTime = steps * Time.fixedDeltaTime;
        body.linearVelocity = (landingPosition - transform.position) / flightTime
            - Physics.gravity * (flightTime + Time.fixedDeltaTime) * 0.5f;
        rollDirection = Vector3.ProjectOnPlane(body.linearVelocity, Vector3.up).normalized;
        isActive = true;
        StartCoroutine(Timer());
    }

    private void OnCollisionEnter(Collision other)
    {
        if (explodeOnCollision)
        {
            Detonate();
            return;
        }

        if (!isActive || hasExploded || hasLanded)
            return;

        foreach (var contact in other.contacts)
        {
            if (Vector3.Dot(contact.normal, Vector3.up) < 0.5f)
                continue;

            var body = GetComponent<Rigidbody>();
            hasLanded = true;
            Vector3 rollVelocity = Vector3.ProjectOnPlane(rollDirection, contact.normal).normalized * groundRollSpeed;
            body.linearVelocity = rollVelocity;
            body.angularVelocity = Vector3.Cross(contact.normal, rollVelocity) / Mathf.Max(0.05f, GetComponent<Collider>().bounds.extents.y);
            body.linearDamping = groundDamping;
            body.angularDamping = groundDamping;
            break;
        }
    }

    private bool TryGetLandingPoint(Inventory owner, out RaycastHit target)
    {
        target = default;
        var camera = Camera.main;
        if (camera == null || Mouse.current == null)
            return false;

        Ray ray = camera.ScreenPointToRay(Mouse.current.position.ReadValue());
        var hits = Physics.RaycastAll(ray, Mathf.Infinity, throwTargetLayers, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        foreach (var hit in hits)
        {
            if (hit.transform.IsChildOf(owner.transform))
                continue;

            target = hit;
            return true;
        }
        return false;
    }

    protected IEnumerator Timer()
    {
        if (explodeOnTimer && isActive && !hasExploded)
        {
            yield return new WaitForSeconds(Mathf.Max(0.01f, timer));
            Detonate();
        }
    }

    private void Detonate()
    {
        if (!isActive || hasExploded)
            return;

        hasExploded = true;
        Explode();
        if (destroyOnceExploded)
            Destroy(gameObject);
    }
    
    public abstract void Explode();
}
