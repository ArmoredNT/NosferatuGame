using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    public static CameraFollow Instance { get; private set; }
    
    [SerializeField] private Transform target;
    
    [SerializeField] private Vector3 offset = new Vector3(0f, 12f, -8f);
    [SerializeField] private float followSmoothTime = 0.15f;
    [SerializeField] private Vector3 fixedRotationEuler = new Vector3(60f, 0f, 0f);

    [Header("Mouse Pan")]
    [SerializeField] private bool enableMousePan = true;
    [SerializeField, Min(0f)] private float maxMousePanDistance = 2.5f;
    [SerializeField, Range(0f, 0.95f)] private float mousePanDeadZone = 0.25f;
    [SerializeField, Min(0.01f)] private float mousePanSmoothTime = 0.2f;
    
    [SerializeField] private float shakeDampingSpeed = 8f;

    [SerializeField] private bool shakeTest;

    private Vector3 followVelocity;
    private Vector3 shakeOffset;
    private Vector3 mousePanOffset;
    private Vector3 mousePanVelocity;
    private Camera followCamera;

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
        followCamera = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (target == null || Time.deltaTime <= 0f)
            return;

        UpdateMousePan();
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
        Vector3 desiredPosition = target.position + offset + mousePanOffset + shakeOffset;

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

    private void UpdateMousePan()
    {
        Vector3 desiredPan = Vector3.zero;
        if (enableMousePan && Application.isFocused && Mouse.current != null)
        {
            Rect viewport = followCamera != null
                ? followCamera.pixelRect
                : new Rect(0f, 0f, Screen.width, Screen.height);
            Vector2 mousePosition = Mouse.current.position.ReadValue();

            if (viewport.width > 0f && viewport.height > 0f && viewport.Contains(mousePosition))
            {
                Vector2 direction = new Vector2(
                    (mousePosition.x - viewport.center.x) / (viewport.width * 0.5f),
                    (mousePosition.y - viewport.center.y) / (viewport.height * 0.5f)
                );
                float strength = Mathf.InverseLerp(mousePanDeadZone, 1f, direction.magnitude);
                strength = Mathf.SmoothStep(0f, 1f, strength);
                direction = direction.normalized * strength;

                Quaternion yaw = Quaternion.Euler(0f, fixedRotationEuler.y, 0f);
                desiredPan = yaw * new Vector3(direction.x, 0f, direction.y) * maxMousePanDistance;
            }
        }

        mousePanOffset = Vector3.SmoothDamp(
            mousePanOffset,
            desiredPan,
            ref mousePanVelocity,
            mousePanSmoothTime
        );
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
