using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/EnemyConfig")]
public class EnemyConfig : ScriptableObject
{
    [Header("General")]
    public float turnThreshold = .2f;

    [Header("Patrol")]
    public float patrolSpeed = 2;
    public float groundCheckDistance = .7f;
    public float wallCheckDistance = .5f;
    public LayerMask groundLayer;
    public LayerMask wallLayer;

    [Header("Chase")]
    public float chaseSpeed = 3;
    public float chaseRange = 5;
    public LayerMask targetLayer;
    public float leashDistance = 3f;

    [Header("Attack")]
    public float meleeRange = 1.2f;
    public int meleeDamage = 2;
    public float meleeCooldown = 1;

    [Header("Damaged")]
    public float knockbackDuration = .2f;
    public float knockbackForce = 30;
    public float knockbackUpForce = 0;      // 0 = no vertical push (ground enemies)

    [Header("Flying")]
    public float flyAcceleration = 25f;
    public float hoverSideDistance = 1.5f;  // horizontal distance from the player
    public float hoverHeight = 1f;          // above her feet = about head height
    public float arriveRadius = 0.1f;
    public float attackStartRange = 2f;
    public float lungeDelay = 0.1f;
    public float lungeDuration = 0.2f;
    public float lungeSpeed = 9f;
    public float deathGravityScale = 2f;
}
