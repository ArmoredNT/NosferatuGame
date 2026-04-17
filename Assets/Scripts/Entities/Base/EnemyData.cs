using UnityEngine;

public enum EnemyMoveStyle
{
    Melee,
    Flanker,
    Ranged,
    Tank
}

[CreateAssetMenu(menuName = "Enemies/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Identity")]
    public string enemyId;
    public EnemyMoveStyle moveStyle;

    [Header("Stats")]
    public int maxHealth = 20;
    public float moveSpeed = 3.5f;
    public int damage = 5;

    [Header("Ranges")]
    public float aggroRange = 30f;
    public float attackRange = 1.8f;
    public float stopDistance = 1.2f;
    public float preferredRange = 6f; // used by ranged
    public float slotRadius = 2.5f;   // radius around player

    [Header("Timing")]
    public float attackCooldown = 1.2f;
    public float windupTime = 0.25f;

    [Header("Movement")]
    public float separationRadius = 1.1f;
    public float separationStrength = 3f;
    public float nearPlayerSteeringDistance = 6f;
    public float repathInterval = 0.25f;
}