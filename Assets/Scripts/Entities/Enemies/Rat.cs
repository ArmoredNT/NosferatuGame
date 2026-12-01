using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Rat : EnemyBaseV2
{
    [Header("Swarm Movement")]
    [SerializeField, Min(0f)] private float moveSpeed = 3.8f;
    [SerializeField, Min(0.1f)] private float neighbourRadius = 5f;
    [SerializeField, Min(0.1f)] private float separationRadius = 0.6f;
    [SerializeField, Min(0.02f)] private float repathInterval = 0.15f;

    [Header("Poison")]
    [SerializeField, Min(1)] private int poisonDamagePerTick = 2;
    [SerializeField, Min(0.1f)] private float poisonDuration = 5f;
    [SerializeField, Min(0.1f)] private float poisonTickInterval = 1f;
    [SerializeField] private GameObject poisonMistPrefab;

    private static readonly HashSet<Rat> swarm = new();
    private float nextRepathTime;
    private bool deathMistReleased;

    private void OnEnable()
    {
        swarm.Add(this);
        nextRepathTime = Time.time + Random.Range(0f, Mathf.Max(0.02f, repathInterval));
    }

    private void OnDisable()
    {
        swarm.Remove(this);
    }

    protected override void Start()
    {
        base.Start();
        agent.speed = moveSpeed;
        if (!agent.isOnNavMesh && NavMesh.SamplePosition(transform.position, out var hit, 2f, agent.areaMask))
            agent.Warp(hit.position);
    }

    private void Update()
    {
        if (hasDied || target == null || Time.timeScale <= 0f || !agent.isOnNavMesh)
            return;

        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;
        if (toTarget.sqrMagnitude <= attackRange * attackRange)
        {
            agent.isStopped = true;
            FaceTarget(15f);
            if (CanAttack())
            {
                StartAttackCooldown();
                DealDamage();
            }
            return;
        }

        agent.isStopped = false;
        if (Time.time < nextRepathTime)
            return;
        nextRepathTime = Time.time + repathInterval;

        Vector3 center = Vector3.zero;
        Vector3 separation = Vector3.zero;
        Vector3 alignment = Vector3.zero;
        int neighbours = 0;
        foreach (var rat in swarm)
        {
            if (rat == null || rat == this || rat.hasDied)
                continue;

            Vector3 away = transform.position - rat.transform.position;
            away.y = 0f;
            float distanceSquared = away.sqrMagnitude;
            if (distanceSquared > neighbourRadius * neighbourRadius)
                continue;

            center += rat.transform.position;
            alignment += rat.agent.velocity;
            neighbours++;
            if (distanceSquared < separationRadius * separationRadius && distanceSquared > 0f)
            {
                float distance = Mathf.Sqrt(distanceSquared);
                separation += away / (distance * Mathf.Max(distance, 0.1f));
            }
        }

        Vector3 steering = toTarget.normalized + separation * 1.5f;
        if (neighbours > 0)
        {
            Vector3 cohesion = center / neighbours - transform.position;
            cohesion.y = 0f;
            steering += cohesion.normalized * 0.35f + alignment.normalized * 0.2f;
        }
        steering.y = 0f;

        Vector3 destination = transform.position + steering.normalized * Mathf.Min(2f, toTarget.magnitude);
        if (NavMesh.SamplePosition(destination, out var hit, 1.5f, agent.areaMask))
            agent.SetDestination(hit.position);
        else
            agent.SetDestination(target.position);
    }

    private void LateUpdate()
    {
        if (enemyAnimator != null && !hasDied)
            UpdateLocomotionAnimation();
    }

    protected override void DealDamage()
    {
        base.DealDamage();
        if (target != null && Time.timeScale > 0f)
            PoisonStatus.Apply(target.GetComponentInParent<Player>(), poisonDamagePerTick, poisonDuration, poisonTickInterval);
    }

    public override void TakeDamage(int damage)
    {
        if (hasDied || damage <= 0)
            return;

        currentHealth -= damage;
        if (StatsManager.Instance != null)
            StatsManager.Instance.damageDealt += damage;
        if (currentHealth <= 0)
            Die();
    }

    public override void Die()
    {
        if (hasDied)
            return;

        hasDied = true;
        swarm.Remove(this);
        DisableDeathInteractions();
        bool explodes = !isLit;
        if (StatsManager.Instance != null)
            StatsManager.Instance.enemiesKilled++;
        if (WaveManager.Instance != null)
            WaveManager.Instance.EnemyDied(this);
        if (!explodes)
        {
            FadeOutAfterDeath();
            return;
        }

        string explosion = Random.value < 0.5f ? "Explode" : "Explode2";
        int state = Animator.StringToHash("Base Layer." + explosion);
        AnimationClip clip = FindDeathClip(state, "Armature|" + explosion);
        if (clip == null)
        {
            ReleaseDeathMist();
            FadeOutAfterDeath();
            return;
        }

        enemyAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        enemyAnimator.gameObject.AddComponent<RatDeathEffects>().Initialize(this);
        enemyAnimator.Play(state, 0, 0f);
        float burstTime = clip.length;
        foreach (var animationEvent in clip.events)
        {
            if (animationEvent.functionName == nameof(RatDeathEffects.ReleaseDeathMist))
            {
                burstTime = animationEvent.time;
                break;
            }
        }

        const float dissolveDuration = 0.3f;
        PlayDeathVisuals(Mathf.Max(0f, burstTime - dissolveDuration), dissolveDuration);
        StartCoroutine(FinishExplosion(clip.length));
    }

    private void FadeOutAfterDeath()
    {
        const float dissolveDuration = 0.35f;
        PlayDeathVisuals(0f, dissolveDuration);
        Destroy(gameObject, dissolveDuration);
    }

    internal void ReleaseDeathMist()
    {
        if (deathMistReleased || poisonMistPrefab == null)
            return;

        deathMistReleased = true;
        Instantiate(poisonMistPrefab, transform.position, Quaternion.identity);
    }

    private IEnumerator FinishExplosion(float duration)
    {
        yield return new WaitForSeconds(duration);
        // Give the Animator its final update before falling back to a mist release.
        yield return null;
        ReleaseDeathMist();
        Destroy(gameObject);
    }
}
