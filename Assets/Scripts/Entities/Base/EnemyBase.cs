using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyBase : MonoBehaviour, IDamagable
{
    [SerializeField] private EnemyData data;

    private Transform player;
    private NavMeshAgent agent;
    private EnemyState state = EnemyState.Inactive;
    
    [SerializeField] private int currentHealth;

    [SerializeField] private bool shouldDropsItems;
    
    [SerializeField] private LootTable lootTable;
    
    [SerializeField] private Transform dropPoint;
    [SerializeField] private float scatterRadius = 1.25f;
    
    private float attackCooldownTimer;
    private float repathTimer;

    private Vector3 slotTarget;
    private bool hasSlotTarget;
    private bool hasDropped = false;

    public EnemyData Data => data;
    public bool IsActive => state != EnemyState.Inactive && state != EnemyState.Dead;

    public void Initialize(Transform playerTransform)
    {
        player = playerTransform;

        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        currentHealth = data.maxHealth;
        attackCooldownTimer = 0f;
        repathTimer = 0f;
        hasSlotTarget = false;

        agent.speed = data.moveSpeed;
        agent.stoppingDistance = data.stopDistance;
        agent.updateRotation = true;
        agent.enabled = true;

        state = EnemyState.Approach;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        if (state == EnemyState.Inactive || state == EnemyState.Dead || player == null)
            return;

        attackCooldownTimer -= Time.deltaTime;
        repathTimer -= Time.deltaTime;

        float sqrDistToPlayer = (player.position - transform.position).sqrMagnitude;
        float nearDist = data.nearPlayerSteeringDistance * data.nearPlayerSteeringDistance;
        bool nearPlayer = sqrDistToPlayer <= nearDist;

        switch (state)
        {
            case EnemyState.Approach:
                if (nearPlayer)
                    UpdateNearPlayerMovement();
                else
                    UpdateFarMovement();

                TryAttackTransition();
                break;

            case EnemyState.AttackWindup:
                FacePlayer();
                break;

            case EnemyState.Recover:
                state = EnemyState.Approach;
                break;
        }
    }

    public void DropLoot()
    {
        if (hasDropped) return;
        hasDropped = true;

        if (lootTable == null) return;

        LootResult[] drops = lootTable.RollLoot();
        Vector3 center = dropPoint != null ? dropPoint.position : transform.position;

        foreach (LootResult drop in drops)
        {
            if (drop.item == null || drop.item.itemPrefab == null)
                continue;

            Vector2 offset2D = Random.insideUnitCircle * scatterRadius;
            Vector3 spawnPos = center + new Vector3(offset2D.x, 0f, offset2D.y);

            GameObject spawned = Instantiate(drop.item.itemPrefab, spawnPos, Quaternion.identity);

            WorldItem item = spawned.GetComponent<WorldItem>();
            if (item != null)
            {
                item.Initialize(drop.item, drop.amount);
            }
        }
    }
    private void UpdateFarMovement()
    {
        if (repathTimer > 0f) return;
        repathTimer = data.repathInterval;

        agent.isStopped = false;
        agent.SetDestination(player.position);
        hasSlotTarget = false;
    }

    private void UpdateNearPlayerMovement()
    {
        if (!hasSlotTarget)
        {
            slotTarget = EnemySlotManager.Instance.GetSlotPosition(this, player.position, data.slotRadius);
            hasSlotTarget = true;
        }

        Vector3 desired = (slotTarget - transform.position).normalized;
        Vector3 separation = ComputeSeparation();
        Vector3 move = desired + separation * data.separationStrength;

        Vector3 target = transform.position + move.normalized * 2f;

        agent.isStopped = false;
        agent.SetDestination(target);

        if ((slotTarget - transform.position).sqrMagnitude < 1.0f)
        {
            slotTarget = EnemySlotManager.Instance.GetSlotPosition(this, player.position, data.slotRadius);
        }
    }

    private Vector3 ComputeSeparation()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, data.separationRadius);
        Vector3 push = Vector3.zero;

        foreach (var hit in hits)
        {
            if (hit.gameObject == gameObject) continue;

            EnemyBase other = hit.GetComponent<EnemyBase>();
            if (other == null || !other.IsActive) continue;

            Vector3 delta = transform.position - other.transform.position;
            float sqr = delta.sqrMagnitude;
            if (sqr > 0.001f)
                push += delta.normalized / sqr;
        }

        push.y = 0f;
        return push;
    }

    private void TryAttackTransition()
    {
        float sqrAttackRange = data.attackRange * data.attackRange;
        if ((player.position - transform.position).sqrMagnitude <= sqrAttackRange &&
            attackCooldownTimer <= 0f)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    private IEnumerator AttackRoutine()
    {
        if (state == EnemyState.AttackWindup) yield break;

        state = EnemyState.AttackWindup;
        agent.isStopped = true;

        FacePlayer();
        yield return new WaitForSeconds(data.windupTime);

        float sqrAttackRange = data.attackRange * data.attackRange;
        if ((player.position - transform.position).sqrMagnitude <= sqrAttackRange)
        {
            IDamagable playerHealth = player.GetComponent<IDamagable>();
            if (playerHealth != null)
                playerHealth.TakeDamage(data.damage);
        }

        attackCooldownTimer = data.attackCooldown;
        agent.isStopped = false;
        state = EnemyState.Recover;
    }

    private void FacePlayer()
    {
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f)
        {
            Quaternion rot = Quaternion.LookRotation(dir.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, Time.deltaTime * 12f);
        }
    }


    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        StatsManager.Instance.damageDealt += damage;
        if (currentHealth <= 0f)
            Die();
    }

    public void Die()
    {
        DropLoot();
        StatsManager.Instance.enemiesKilled += 1;
        state = EnemyState.Dead;
        agent.isStopped = true;
        EnemySlotManager.Instance.ReleaseSlot(this);
        EnemyPool.Instance.Release(this);
    }

    private void OnDisable()
    {
        if (EnemySlotManager.HasInstance)
            EnemySlotManager.Instance.ReleaseSlot(this);
    }
}