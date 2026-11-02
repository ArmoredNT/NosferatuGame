using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Ghoul : EnemyBaseV2
{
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

        if (target == null)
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
        Vector3 playerDirection =
            (target.position - transform.position).normalized;

        Vector3 separation = CalculateSeparation();
        Vector3 cohesion = CalculateCohesion();
        Vector3 alignment = CalculateAlignment();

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

    private List<Ghoul> GetNeighbours()
    {
        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            neighbourRadius,
            ghoulLayer
        );

        List<Ghoul> neighbours = new();

        foreach (Collider hit in hits)
        {
            Ghoul ghoul = hit.GetComponent<Ghoul>();

            if (ghoul != null && ghoul != this)
                neighbours.Add(ghoul);
        }

        return neighbours;
    }

    private Vector3 CalculateSeparation()
    {
        List<Ghoul> neighbours = GetNeighbours();

        Vector3 force = Vector3.zero;

        foreach (Ghoul ghoul in neighbours)
        {
            float distance = Vector3.Distance(
                transform.position,
                ghoul.transform.position
            );

            if (distance > separationRadius)
                continue;

            Vector3 away =
                transform.position - ghoul.transform.position;
            
            force += away.normalized /
                     Mathf.Max(distance, 0.1f);
        }

        return force;
    }

    private Vector3 CalculateCohesion()
    {
        List<Ghoul> neighbours = GetNeighbours();

        if (neighbours.Count == 0)
            return Vector3.zero;

        Vector3 centre = Vector3.zero;

        foreach (Ghoul ghoul in neighbours)
            centre += ghoul.transform.position;

        centre /= neighbours.Count;

        return (centre - transform.position).normalized;
    }

    private Vector3 CalculateAlignment()
    {
        List<Ghoul> neighbours = GetNeighbours();

        if (neighbours.Count == 0)
            return Vector3.zero;

        Vector3 averageVelocity = Vector3.zero;

        foreach (Ghoul ghoul in neighbours)
        {
            averageVelocity += ghoul.agent.velocity;
        }

        averageVelocity /= neighbours.Count;

        return averageVelocity.normalized;
    }
    
    private void TryAttack()
    {
        if (!CanAttack())
            return;

        agent.isStopped = true;

        FaceTarget();

        // Animator.SetTrigger("Attack");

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

        // Animator.SetTrigger("Lunge");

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

        // Animator.SetTrigger("Stumble");

        yield return new WaitForSeconds(stumbleDuration);

        agent.speed = moveSpeed * LightSpeedMultiplier;
        state = State.Chasing;
    }

    private void UpdateStumble()
    {
        agent.speed =
            moveSpeed * stumbleSpeedMultiplier * LightSpeedMultiplier;

        agent.SetDestination(target.position);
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
        if (WaveManager.Instance != null)
            WaveManager.Instance.EnemyDied(this);
        //DropLoot();
        //StatsManager.Instance.enemiesKilled += 1;
        //state = EnemyState.Dead;
        //agent.isStopped = true;
       // EnemySlotManager.Instance.ReleaseSlot(this);
        //EnemyPool.Instance.Release(this);
        Destroy(gameObject);
    }
}
