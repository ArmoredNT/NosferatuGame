
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

[RequireComponent(typeof(CharacterController))]
public class Movement : MonoBehaviour
{
    [SerializeField] private Transform tempAim;

    [SerializeField] private InputActionReference moveAction;

    [SerializeField] private float maxMoveSpeed = 6f;
    [SerializeField] private float rotationSpeed = 15f;

    [SerializeField] private AnimationCurve accelerationCurve =
        AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [SerializeField] private AnimationCurve decelerationCurve =
        AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

    [SerializeField] private float accelerationDuration = 0.2f;
    [SerializeField] private float decelerationDuration = 0.15f;

    [SerializeField] private AnimationCurve directionChangeCurve =
        AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [SerializeField] private float directionChangeDuration = 0.1f;

    [SerializeField] private float gravity = -20f;
    [SerializeField] private float groundedGravity = -2f;

    [SerializeField] private LayerMask aimLayer;
    [SerializeField] private bool rotateTowardMouse = true;
    [SerializeField] private Camera targetCamera;

    [SerializeField] private Animator animator;

    [SerializeField, Range(-1f, 1f)]
    private float xAlignment;

    [SerializeField, Range(-1f, 1f)]
    private float yAlignment;

    [Header("Movement Slowdown")]
    [SerializeField] private float slowTransitionSpeed = 8f;

    private readonly HashSet<DifficultTerrain> _slowZones = new();

    private float _currentSpeedMultiplier = 1f;

    private CharacterController _controller;

    private Vector2 _rawMoveInput;
    private Vector3 _moveInput;
    private Vector3 _currentDirection;
    private Vector3 _targetDirection;

    private float _directionChangeTime;
    private float _verticalVelocity;
    private float _currentMoveSpeed;
    private float _accelerationTime;
    private float _decelerationTime;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();

        if (targetCamera == null)
            targetCamera = Camera.main;

        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        if (moveAction != null && moveAction.action != null)
            moveAction.action.Enable();
    }

    private void OnDisable()
    {
        if (moveAction != null && moveAction.action != null)
            moveAction.action.Disable();

        _slowZones.Clear();
        _currentSpeedMultiplier = 1f;
    }

    private void Update()
    {
        ReadInput();
        ConvertInput();
        ApplyGravity();
        UpdateTargetDirection();
        UpdateDirection();
        UpdateSpeed();
        Move();
        RotateCharacter();
        LegAnimations();
    }

    private void ReadInput()
    {
        _rawMoveInput = Vector2.zero;

        if (moveAction != null && moveAction.action != null)
            _rawMoveInput = moveAction.action.ReadValue<Vector2>();
    }

    private void ConvertInput()
    {
        _moveInput = new Vector3(
            _rawMoveInput.x,
            0f,
            _rawMoveInput.y
        ).normalized;
    }

    private void ApplyGravity()
    {
        if (_controller.isGrounded && _verticalVelocity < 0f)
            _verticalVelocity = groundedGravity;
        else
            _verticalVelocity += gravity * Time.deltaTime;
    }

    private void UpdateTargetDirection()
    {
        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;

        Vector3 newTarget = (
            forward * _moveInput.z +
            right * _moveInput.x
        ).normalized;

        if (newTarget.sqrMagnitude > 0.001f)
        {
            if (Vector3.Dot(_targetDirection, newTarget) < 0.99f)
                _directionChangeTime = 0f;

            _targetDirection = newTarget;
        }
    }

    private void UpdateDirection()
    {
        if (_targetDirection.sqrMagnitude <= 0.001f)
            return;

        _directionChangeTime += Time.deltaTime;

        float t = directionChangeDuration > 0f ? Mathf.Clamp01(_directionChangeTime / directionChangeDuration) : 1f;

        float curveT = directionChangeCurve.Evaluate(t);

        _currentDirection = Vector3.Slerp(_currentDirection, _targetDirection, curveT).normalized;
    }

    private void UpdateSpeed()
    {
        bool hasInput = _moveInput.sqrMagnitude > 0.001f;

        if (hasInput)
        {
            _decelerationTime = 0f;
            _accelerationTime += Time.deltaTime;

            float t = accelerationDuration > 0f ? Mathf.Clamp01(_accelerationTime / accelerationDuration) : 1f;

            _currentMoveSpeed = accelerationCurve.Evaluate(t) * maxMoveSpeed;
        }
        else
        {
            _accelerationTime = 0f;
            _decelerationTime += Time.deltaTime;

            float t = decelerationDuration > 0f ? Mathf.Clamp01(_decelerationTime / decelerationDuration) : 1f;

            _currentMoveSpeed = decelerationCurve.Evaluate(t) * maxMoveSpeed;

            if (t >= 1f)
                _currentMoveSpeed = 0f;
        }
    }

    public void AddSlowZone(DifficultTerrain zone)
    {
        if (zone != null)
            _slowZones.Add(zone);
    }

    public void RemoveSlowZone(DifficultTerrain zone)
    {
        _slowZones.Remove(zone);
    }

    private float GetTargetSpeedMultiplier()
    {
        float multiplier = 1f;

        foreach (DifficultTerrain zone in _slowZones)
        {
            if (zone != null && zone.isActiveAndEnabled)
            {
                multiplier = Mathf.Min(multiplier, zone.SpeedMultiplier);
            }
        }

        return multiplier;
    }

    private void Move()
    {
        float targetMultiplier = GetTargetSpeedMultiplier();

        _currentSpeedMultiplier = Mathf.MoveTowards(_currentSpeedMultiplier, targetMultiplier, slowTransitionSpeed * Time.deltaTime);

        Vector3 horizontalVelocity = _currentDirection * (_currentMoveSpeed * _currentSpeedMultiplier);

        Vector3 verticalMove = Vector3.up * _verticalVelocity;

        _controller.Move((horizontalVelocity + verticalMove) * Time.deltaTime);
    }

    private void RotateCharacter()
    {
        if (!rotateTowardMouse || targetCamera == null || Mouse.current == null)
            return;

        Ray ray = targetCamera.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        Plane plane = new Plane(
            Vector3.up,
            transform.position
        );

        Ray ray2 = targetCamera.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        Vector3 mouseWorldPosition;

        if (Physics.Raycast(
            ray2,
            out RaycastHit hit,
            Mathf.Infinity,
            aimLayer))
        {
            mouseWorldPosition = hit.point;
        }
        else if (plane.Raycast(ray, out float distance))
        {
            mouseWorldPosition = ray.GetPoint(distance);
        }
        else
        {
            return;
        }

        Vector3 lookDirection =
            mouseWorldPosition - transform.position;

        if (tempAim != null)
            tempAim.position = mouseWorldPosition;

        lookDirection.y = 0f;

        if (lookDirection.sqrMagnitude <= 0.001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(
            lookDirection.normalized,
            Vector3.up
        );

        float signedAngle = Vector3.SignedAngle(
            transform.rotation * Vector3.forward,
            targetRotation * Vector3.forward,
            Vector3.up
        );

        signedAngle = (
            Mathf.Clamp(signedAngle, -5f, 5f) * 0.1f
        ) + 0.5f;

        if (animator != null)
            animator.SetFloat("TurnAmount", signedAngle);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    private void LegAnimations()
    {
        Vector3 localMove =
            transform.InverseTransformDirection(_moveInput);

        Vector2 animationDirection = new Vector2(
            localMove.x,
            localMove.z
        );

        xAlignment = localMove.x;
        yAlignment = localMove.z;

        if (animator != null)
        {
            animator.SetFloat("X", localMove.x);
            animator.SetFloat("Y", localMove.z);
        }
    }
}
