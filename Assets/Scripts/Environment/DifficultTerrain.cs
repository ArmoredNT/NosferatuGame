using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class DifficultTerrain : MonoBehaviour
{
    [SerializeField, Range(0.1f, 1f)]
    private float speedMultiplier = 0.5f;

    public float SpeedMultiplier => speedMultiplier;

    private void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Movement movement))
        {
            movement.AddSlowZone(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Movement movement))
        {
            movement.RemoveSlowZone(this);
        }
    }
}