using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Ghoul : EnemyBaseV2
{
    private static readonly int Slam = Animator.StringToHash("Slam");
    private static readonly int LungeAnimation = Animator.StringToHash("Lunge");
    private static readonly int Death = Animator.StringToHash("Base Layer.Death");
    private const float DeathBlendDuration = 0.08f;
    private const float DeathPlaybackSpeed = 1.5f;

    private enum State
    {
        Chasing,
        Wandering,
        Stumbling,
        Lunging,
        Attacking
    }

    [Header("SELF DESTRUCT")] 
    [SerializeField] private bool shouldDie;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private LayerMask groundLayers = 1;

    [Header("Regeneration")]
    [SerializeField, Min(0f)] private float healthRegenPerSecond = 1f;

    [Header("Boids")]
    [SerializeField] private float neighbourRadius = 4f;
    [SerializeField] private float separationRadius = 1.5f;

    [SerializeField] private float cohesionWeight = 0.8f;
    [SerializeField] private float separationWeight = 2f;
    [SerializeField] private float alignmentWeight = 0.5f;

    [SerializeField] private LayerMask ghoulLayer;

    [Header("Lunge")]
    [SerializeField] private float lungeMinRange = 2f;
    [SerializeField] private float lungeMaxRange = 4f;
    [SerializeField] private float lungeChance = 0.2f;
    [SerializeField] private float lungeSpeed = 8f;
    [SerializeField] private float lungeDuration = 0.35f;
    [SerializeField] private float lungeCheckInterval = 1f;

    [Header("Stumbling")]
    [SerializeField] private float stumbleChance = 0.05f;
    [SerializeField] private float stumbleCheckInterval = 2f;
    [SerializeField] private float stumbleDuration = 1.5f;
    [SerializeField] private float stumbleSpeedMultiplier = 0.3f;

    [Header("Losing Target")]
    [SerializeField] private float loseTargetChance = 0.02f;
    [SerializeField] private float loseTargetCheckInterval = 3f;
    [SerializeField] private float wanderDuration = 4f;
    [SerializeField] private float wanderRadius = 6f;

    private State state = State.Chasing;

    private float nextStumbleCheck;
    private float nextLoseTargetCheck;
    private float nextLungeCheck;

    private Vector3 wanderPosition;
    private float regenerationProgress;
    private float nextMovementUpdate;
    private readonly Collider[] neighbourHits = new Collider[128];
    private readonly HashSet<Ghoul> neighbours = new();
    private Transform model;
    private BoxCollider hitbox;
    private Vector3 authoredModelPosition;
    private Vector3 authoredHitboxCenter;

    protected override void Start()
    {
        base.Start();
        nextMovementUpdate = Time.time + Random.Range(0f, 0.15f);
        if (enemyAnimator != null && enemyAnimator.transform != transform)
        {
            model = enemyAnimator.transform;
            authoredModelPosition = model.localPosition;
            hitbox = GetComponent<BoxCollider>();
            if (hitbox != null)
                authoredHitboxCenter = hitbox.center;
        }
    }

    private float LightSpeedMultiplier => isLit ? 0.5f : 1f;
    
    private void Update()
    {
        if (hasDied)
            return;

        if (shouldDie)
        {
            Die();
            return;
        }

        RegenerateHealth();

        if (target == null || Time.timeScale <= 0f || !agent.isOnNavMesh)
            return;

        switch (state)
        {
            case State.Chasing:
                UpdateChase();
                break;

            case State.Wandering:
                UpdateWander();
                break;

            case State.Stumbling:
                UpdateStumble();
                break;
        }

    }

    private void RegenerateHealth()
    {
        if (isLit || currentHealth <= 0 || currentHealth >= maxHealth)
        {
            regenerationProgress = 0f;
            return;
        }

        regenerationProgress += healthRegenPerSecond * Time.deltaTime;
        int recoveredHealth = Mathf.FloorToInt(regenerationProgress);
        if (recoveredHealth > 0)
        {
            currentHealth = Mathf.Min(maxHealth, currentHealth + recoveredHealth);
            regenerationProgress -= recoveredHealth;
        }
    }

    private void LateUpdate()
    {
        if (enemyAnimator == null || hasDied)
            return;

        UpdateLocomotionAnimation();
        if (model == null || !agent.isOnNavMesh)
            return;

        float navigationHeight = transform.position.y - agent.baseOffset * transform.lossyScale.y;
        Vector3 probe = new Vector3(transform.position.x, navigationHeight + 0.65f, transform.position.z);
        if (!Physics.Raycast(probe, Vector3.down, out RaycastHit floor, 2f, groundLayers, QueryTriggerInteraction.Ignore)
            || floor.normal.y < 0.45f)
            return;

        // Keep the animated model and its hitbox on the physical floor while the agent follows the NavMesh.
        float modelHeight = model.parent.TransformPoint(authoredModelPosition).y;
        Vector3 correction = Vector3.up * (floor.point.y - modelHeight + 0.01f);
        model.localPosition = authoredModelPosition + model.parent.InverseTransformVector(correction);
        if (hitbox != null)
            hitbox.center = authoredHitboxCenter + transform.InverseTransformVector(correction);
    }
    
    private void UpdateChase()
    {
        agent.speed = moveSpeed * LightSpeedMultiplier;

        float distance = DistanceToTarget();

        if (distance <= attackRange)
        {
            TryAttack();
            return;
        }

        if (TryLunge(distance))
            return;

        if (TryStumble())
            return;

        if (TryLoseTarget())
            return;

        MoveUsingBoids();
    }
    
    private void MoveUsingBoids()
    {
        if (Time.time < nextMovementUpdate)
            return;
        nextMovementUpdate = Time.time + 0.15f;
        Vector3 playerDirection =
            (target.position - transform.position).normalized;

        CalculateBoids(out Vector3 separation, out Vector3 cohesion, out Vector3 alignment);

        Vector3 desiredDirection =
            playerDirection +
            separation * separationWeight +
            cohesion * cohesionWeight +
            alignment * alignmentWeight;

        desiredDirection.y = 0;

        if (desiredDirection.sqrMagnitude < 0.01f)
            desiredDirection = playerDirection;

        desiredDirection.Normalize();
        
        Vector3 desiredPosition =
            transform.position + desiredDirection * 3f;

        if (NavMesh.SamplePosition(
                desiredPosition,
                out NavMeshHit hit,
                2f,
                NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
        else
        {
            agent.SetDestination(target.position);
        }
    }

    private void CalculateBoids(out Vector3 separation, out Vector3 cohesion, out Vector3 alignment)
    {
        separation = Vector3.zero;
        cohesion = Vector3.zero;
        alignment = Vector3.zero;
        neighbours.Clear();
        Vector3 position = transform.position;
        int count = Physics.OverlapSphereNonAlloc(position, neighbourRadius, neighbourHits, ghoulLayer);
        for (int i = 0; i < count; i++)
        {
            var ghoul = neighbourHits[i].GetComponentInParent<Ghoul>();
            neighbourHits[i] = null;
            if (ghoul == null || ghoul == this || ghoul.hasDied || !neighbours.Add(ghoul))
                continue;
            Vector3 away = position - ghoul.transform.position;
            float distanceSquared = away.sqrMagnitude;
            if (distanceSquared <= separationRadius * separationRadius && distanceSquared > 0f)
            {
                float distance = Mathf.Sqrt(distanceSquared);
                separation += away / (distance * Mathf.Max(distance, 0.1f));
            }
            cohesion += ghoul.transform.position;
            alignment += ghoul.agent.velocity;
        }
        if (neighbours.Count > 0)
        {
            cohesion = (cohesion / neighbours.Count - position).normalized;
            alignment.Normalize();
        }
    }
    private void TryAttack()
    {
        if (!CanAttack())
            return;

        agent.isStopped = true;

        FaceTarget();

        if (enemyAnimator != null)
            enemyAnimator.SetTrigger(Slam);

        DealDamage();

        StartAttackCooldown();

        StartCoroutine(AttackRecovery());
    }

    private IEnumerator AttackRecovery()
    {
        state = State.Attacking;

        yield return new WaitForSeconds(0.6f);

        agent.isStopped = false;
        state = State.Chasing;
    }
    
    private bool TryLunge(float distance)
    {
        if (isLit)
            return false;

        if (Time.time < nextLungeCheck)
            return false;

        nextLungeCheck = Time.time + lungeCheckInterval;

        if (distance < lungeMinRange ||
            distance > lungeMaxRange)
            return false;

        if (Random.value > lungeChance)
            return false;

        StartCoroutine(Lunge());

        return true;
    }

    private IEnumerator Lunge()
    {
        state = State.Lunging;

        agent.isStopped = true;

        Vector3 direction =
            (target.position - transform.position).normalized;

        direction.y = 0;

        if (enemyAnimator != null)
            enemyAnimator.SetTrigger(LungeAnimation);

        float timer = 0f;
        bool hitPlayer = false;

        while (timer < lungeDuration && !isLit)
        {
            timer += Time.deltaTime;

            agent.Move(
                direction * (lungeSpeed * LightSpeedMultiplier * Time.deltaTime)
            );

            if (!hitPlayer &&
                DistanceToTarget() <= attackRange)
            {
                hitPlayer = true;
                DealDamage();
            }

            yield return null;
        }

        yield return new WaitForSeconds(0.5f);

        agent.isStopped = false;
        state = State.Chasing;
    }
    
    private bool TryStumble()
    {
        if (Time.time < nextStumbleCheck)
            return false;

        nextStumbleCheck =
            Time.time + stumbleCheckInterval;

        if (Random.value > stumbleChance)
            return false;

        StartCoroutine(Stumble());

        return true;
    }

    private IEnumerator Stumble()
    {
        state = State.Stumbling;

        yield return new WaitForSeconds(stumbleDuration);

        agent.speed = moveSpeed * LightSpeedMultiplier;
        state = State.Chasing;
    }

    private void UpdateStumble()
    {
        agent.speed =
            moveSpeed * stumbleSpeedMultiplier * LightSpeedMultiplier;

        if (Time.time >= nextMovementUpdate)
        {
            nextMovementUpdate = Time.time + 0.15f;
            agent.SetDestination(target.position);
        }
    }
    
    private bool TryLoseTarget()
    {
        if (Time.time < nextLoseTargetCheck)
            return false;

        nextLoseTargetCheck =
            Time.time + loseTargetCheckInterval;

        if (Random.value > loseTargetChance)
            return false;

        StartCoroutine(LoseTarget());

        return true;
    }

    private IEnumerator LoseTarget()
    {
        state = State.Wandering;

        ChooseWanderPosition();

        yield return new WaitForSeconds(wanderDuration);

        state = State.Chasing;
    }

    private void UpdateWander()
    {
        agent.speed = moveSpeed * 0.7f * LightSpeedMultiplier;

        if (!agent.pathPending &&
            agent.remainingDistance < 1f)
        {
            ChooseWanderPosition();
        }
    }

    private void ChooseWanderPosition()
    {
        Vector3 randomPosition =
            transform.position +
            Random.insideUnitSphere * wanderRadius;

        randomPosition.y = transform.position.y;

        if (NavMesh.SamplePosition(
                randomPosition,
                out NavMeshHit hit,
                wanderRadius,
                NavMesh.AllAreas))
        {
            wanderPosition = hit.position;
            agent.SetDestination(wanderPosition);
        }
    }

    public override void TakeDamage(int damage)
    {
        if (hasDied)
            return;

        regenerationProgress = 0f;
        currentHealth -= damage;
        StatsManager.Instance.damageDealt += damage;
        if (currentHealth <= 0f)
            Die();
    }

    public override void Die()
    {
        if (hasDied)
            return;
        hasDied = true;
        StopAllCoroutines();
        DisableDeathInteractions();
        if (WaveManager.Instance != null)
            WaveManager.Instance.EnemyDied(this);

        AnimationClip clip = FindDeathClip(Death, "Death");
        const float dissolveDuration = 0.65f;
        if (clip == null)
        {
            PlayDeathVisuals(0f, dissolveDuration);
            Destroy(gameObject, dissolveDuration);
            return;
        }

        enemyAnimator.ResetTrigger(Slam);
        enemyAnimator.ResetTrigger(LungeAnimation);
        enemyAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        enemyAnimator.CrossFadeInFixedTime(Death, DeathBlendDuration, 0, 0f);
        float deathDuration = clip.length / DeathPlaybackSpeed + DeathBlendDuration;
        PlayDeathVisuals(Mathf.Max(0f, deathDuration - dissolveDuration), dissolveDuration);
        Destroy(gameObject, deathDuration);
    }
}
