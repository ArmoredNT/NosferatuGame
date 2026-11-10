using UnityEngine;

public class HandheldLightSource : LightSourceItem
{
    [Header("Held Pose")]
    [SerializeField] private Vector3 heldPosition = new Vector3(0.25f, 0f, 0f);
    [SerializeField] private Vector3 heldRotation;

    private bool isEquipped;

    public override void Interact(GameObject origin)
    {
        if (!isEquipped)
            base.Interact(origin);
    }

    public void Equip()
    {
        isEquipped = true;
        transform.localPosition = heldPosition;
        transform.localRotation = Quaternion.Euler(heldRotation);

        foreach (Collider itemCollider in GetComponentsInChildren<Collider>(true))
            itemCollider.enabled = false;

        foreach (Rigidbody body in GetComponentsInChildren<Rigidbody>(true))
        {
            body.isKinematic = true;
            body.useGravity = false;
        }

        gameObject.layer = LayerMask.NameToLayer("Default");
        DisableInteractText();
    }
}
