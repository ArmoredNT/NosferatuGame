using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public static CameraFollow Instance { get; private set; }
    
    [SerializeField] private Transform target;
    
    [SerializeField] private Vector3 offset = new Vector3(0f, 12f, -8f);
    [SerializeField] private float followSmoothTime = 0.15f;
    [SerializeField] private Vector3 fixedRotationEuler = new Vector3(60f, 0f, 0f);
    
    [SerializeField] private float shakeDampingSpeed = 8f;

    [SerializeField] private bool shakeTest;

    private Vector3 followVelocity;
    private Vector3 shakeOffset;

    private float currentShakeDuration;
    private float currentShakeStrength;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        UpdateShake();
        FollowTarget();
        ApplyRotation();

        if (shakeTest)
        {
            shakeTest = false;
            Shake(0.4f, 1f);
        }
    }

    public void Shake(float duration, float strength)
    {
        if (duration <= 0f || strength <= 0f)
            return;

        currentShakeDuration = Mathf.Max(currentShakeDuration, duration);
        currentShakeStrength = Mathf.Max(currentShakeStrength, strength);
    }

    private void FollowTarget()
    {
        Vector3 desiredPosition = target.position + offset + shakeOffset;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref followVelocity,
            followSmoothTime
        );
    }

    private void ApplyRotation()
    {
        transform.rotation = Quaternion.Euler(fixedRotationEuler);
    }

    private void UpdateShake()
    {
        if (currentShakeDuration > 0f)
        {
            currentShakeDuration -= Time.deltaTime;

            Vector2 randomCircle = Random.insideUnitCircle * currentShakeStrength;
            shakeOffset = new Vector3(randomCircle.x, 0f, randomCircle.y);

            currentShakeStrength = Mathf.Lerp(
                currentShakeStrength,
                0f,
                shakeDampingSpeed * Time.deltaTime
            );

            if (currentShakeDuration <= 0f)
            {
                currentShakeDuration = 0f;
            }
        }
        else
        {
            shakeOffset = Vector3.Lerp(
                shakeOffset,
                Vector3.zero,
                shakeDampingSpeed * Time.deltaTime
            );

            currentShakeStrength = 0f;
        }
    }
}