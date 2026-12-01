using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Bloodhound : EnemyBaseV2
{
    private static readonly int Turn = Animator.StringToHash("Turn");
    private static readonly int Pounce = Animator.StringToHash("Pounce");

    private enum State
    {
        Circling,
        AttackRun,
        Recovering
    }

    [Header("DON'T PUSH")] [SerializeField] bool shouldExplode;
    
    [Header("Pack")]
    [SerializeField] private BloodhoundPack pack;

    [Header("Circling")]
    [SerializeField] private float circleRadius = 5f;
    [SerializeField] private float circleSpeed = 50f;
    [SerializeField] private float circlePointUpdateRate = 0.2f;

    [Header("Attack Run")]
    [SerializeField] private float attackSpeed = 6f;
    [SerializeField] private float circleMoveSpeed = 3.5f;
    [SerializeField] private float recoveryTime = 1.5f;

    private State state = State.Circling;

    private float circleAngle;
    private float nextCircleUpdate;
    private float nextAttackPathUpdate;

    private bool attackConnected;

    public bool IsAttacking => state == State.AttackRun;

    protected override void Start()
    {
        base.Start();

        circleAngle = Random.Range(0f, 360f);
        nextCircleUpdate = Time.time + Random.Range(0f, Mathf.Max(0.02f, circlePointUpdateRate));

        if (pack != null)
            pack.Register(this);
    }

    public override void TakeDamage(int damage)
    {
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
        DisableDeathInteractions();
        if (WaveManager.Instance != null)
            WaveManager.Instance.EnemyDied(this);
        if (pack != null)
            pack.Unregister(this);
        const float dissolveDuration = 0.55f;
        PlayDeathVisuals(0f, dissolveDuration);
        Destroy(gameObject, dissolveDuration);
        //DropLoot();
        //StatsManager.Instance.enemiesKilled += 1;
        //state = EnemyState.Dead;
        //agent.isStopped = true;
        // EnemySlotManager.Instance.ReleaseSlot(this);
        //EnemyPool.Instance.Release(this);
    }

    private void OnDestroy()
    {
        if (pack != null)
            pack.Unregister(this);
    }

    private void Update()
    {
        if (shouldExplode) Die();
        if (hasDied || target == null || Time.timeScale <= 0f || !agent.isOnNavMesh)
            return;

        switch (state)
        {
            case State.Circling:
                CirclePlayer();
                break;

            case State.AttackRun:
                AttackPlayer();
                break;

            case State.Recovering:
                CirclePlayer();
                break;
        }

        if (isLit) shouldExplode = true;
    }

    private void CirclePlayer()
    {
        agent.speed = circleMoveSpeed;

        circleAngle += circleSpeed * Time.deltaTime;

        if (Time.time < nextCircleUpdate)
            return;

        nextCircleUpdate = Time.time + circlePointUpdateRate;

        float radians = circleAngle * Mathf.Deg2Rad;

        Vector3 offset = new Vector3(Mathf.Cos(radians), 0, Mathf.Sin(radians)) * circleRadius;

        Vector3 desiredPosition = target.position + offset;

        if (NavMesh.SamplePosition(
                desiredPosition,
                out NavMeshHit hit,
                2f,
                NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }

        FaceTarget();
    }

    private void LateUpdate()
    {
        if (enemyAnimator == null || hasDied)
            return;

        Vector3 velocity = UpdateLocomotionAnimation();
        float turn = transform.InverseTransformDirection(velocity.normalized).x;
        enemyAnimator.SetFloat(Turn, turn, 0.1f, Time.deltaTime);
    }

    public void BeginAttackRun()
    {
        if (state == State.AttackRun)
            return;

        attackConnected = false;
        nextAttackPathUpdate = 0f;
        state = State.AttackRun;
    }

    private void AttackPlayer()
    {
        agent.speed = attackSpeed;
        if (Time.time >= nextAttackPathUpdate)
        {
            nextAttackPathUpdate = Time.time + 0.15f;
            agent.SetDestination(target.position);
        }

        float distance = DistanceToTarget();

        if (distance <= attackRange && !attackConnected)
        {
            attackConnected = true;

            agent.isStopped = true;
            FaceTarget();
            
            if (enemyAnimator != null)
                enemyAnimator.SetTrigger(Pounce);

            DealDamage();

            StartCoroutine(Recover());
        }
    }

    private IEnumerator Recover()
    {
        state = State.Recovering;

        yield return new WaitForSeconds(recoveryTime);

        agent.isStopped = false;
        state = State.Circling;
    }
}
