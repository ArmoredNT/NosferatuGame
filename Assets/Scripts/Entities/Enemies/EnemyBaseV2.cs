using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public abstract class EnemyBaseV2 : MonoBehaviour, IDamagable
{
    private static readonly int Moving = Animator.StringToHash("Moving");
    private static readonly int GroundSpeed = Animator.StringToHash("GroundSpeed");

    [Header("Health")]
    [SerializeField] protected int maxHealth;
    [SerializeField] protected int currentHealth;
    
    [Header("Target")]
    [SerializeField] public Transform target;

    [Header("Combat")]
    [SerializeField] protected float attackRange = 1.5f;
    [SerializeField] protected float attackCooldown = 1.5f;
    [SerializeField] protected int damage = 10;
    
    [Header("Light")]
    [SerializeField] protected bool isLit = false;

    protected NavMeshAgent agent;
    protected Animator enemyAnimator;
    protected float nextAttackTime;
    protected bool hasDied;

    protected virtual void Awake()
    {
        currentHealth = maxHealth;
        
        agent = GetComponent<NavMeshAgent>();
        foreach (var animator in GetComponentsInChildren<Animator>())
        {
            if (animator.runtimeAnimatorController == null)
                continue;

            enemyAnimator = animator;
            break;
        }
    }

    protected virtual void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null)
                target = player.transform;
        }
    }

    protected bool CanAttack()
    {
        return Time.time >= nextAttackTime;
    }

    protected Vector3 UpdateLocomotionAnimation()
    {
        Vector3 velocity = agent.isOnNavMesh ? agent.velocity : Vector3.zero;
        velocity.y = 0f;
        bool moving = velocity.sqrMagnitude > 0.01f;
        enemyAnimator.SetBool(Moving, moving);

        // The clips' stride speeds are measured in model space.
        float modelSpeed = enemyAnimator.transform.InverseTransformVector(velocity).magnitude;
        enemyAnimator.SetFloat(GroundSpeed, modelSpeed);
        return velocity;
    }

    protected AnimationClip FindDeathClip(int state, string clipName)
    {
        if (enemyAnimator == null || !enemyAnimator.isActiveAndEnabled ||
            enemyAnimator.runtimeAnimatorController == null || !enemyAnimator.HasState(0, state))
            return null;

        foreach (var clip in enemyAnimator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == clipName)
                return clip;
        }

        return null;
    }

    protected void DisableDeathInteractions()
    {
        agent.enabled = false;
        foreach (var hitbox in GetComponentsInChildren<Collider>())
            hitbox.enabled = false;
    }

    protected void PlayDeathVisuals(float delay, float duration)
    {
        gameObject.AddComponent<EnemyDeathVisuals>().Begin(delay, duration);
    }

    protected void StartAttackCooldown()
    {
        nextAttackTime = Time.time + attackCooldown;
    }

    protected float DistanceToTarget()
    {
        if (target == null)
            return Mathf.Infinity;

        return Vector3.Distance(transform.position, target.position);
    }

    protected void FaceTarget(float speed = 8f)
    {
        if (target == null)
            return;

        Vector3 direction = target.position - transform.position;
        direction.y = 0;

        if (direction.sqrMagnitude < 0.01f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            speed * Time.deltaTime
        );
    }
    
    protected virtual void DealDamage()
    {
        if (target == null || Time.timeScale <= 0f)
            return;

        IDamagable damageable = target.GetComponentInParent<IDamagable>();
        damageable?.TakeDamage(damage);
    }

    public abstract void TakeDamage(int damage);
    public abstract void Die();

    public void SetIsLit(bool isLit)
    {
        this.isLit = isLit;
    }
}
