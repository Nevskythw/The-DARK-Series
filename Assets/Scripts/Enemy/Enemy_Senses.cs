using Unity.VisualScripting;
using UnityEngine;

public class Enemy_Senses : MonoBehaviour
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private EnemyConfig config;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform[] wallChecks;
    [SerializeField] private Transform attackPoint;

    [Header("Patrolling Area")]
    [SerializeField] private BoxCollider2D patrolArea;

    public bool HasPatrolArea => patrolArea != null;
    public float PatrolMinX => GetPatrolBounds().min.x;
    public float PatrolMaxX => GetPatrolBounds().max.x;

    public bool IsAtCliff() => !Physics2D.Raycast(groundCheck.position, Vector2.down, config.groundCheckDistance, config.groundLayer);
    public bool IsHittingWall()
    {
        Vector2 dir = Vector2.right * enemy.FacingDirection;
        foreach(Transform check in wallChecks)
        {
            bool hitWall = Physics2D.Raycast(check.position, dir, config.wallCheckDistance, config.wallLayer);
            if (hitWall)
                return true;
        }
        return false;
    }


    public Transform GetChaseTarget()
    {
        Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, config.chaseRange, config.targetLayer);

        if (!hit)
            return null;

        if (!IsInsideChaseZone(hit.transform.position.x))
            return null;

        Player player = hit.GetComponent<Player>();
        if (player.currentState == player.deathState)
            return null;

        return hit.transform;
    }

    public bool IsInMeleeRange(Transform target)
    {
        if (!target)
            return false;

        Collider2D col = target.GetComponent<Collider2D>();
        Vector2 closest = col ? col.ClosestPoint(attackPoint.position) : (Vector2)target.position;

        return Vector2.Distance(closest, attackPoint.position) <= config.meleeRange;
    }

    private Bounds GetPatrolBounds()
    {
        Vector2 size = Vector2.Scale(patrolArea.size, patrolArea.transform.lossyScale);
        Vector3 center = patrolArea.transform.TransformPoint(patrolArea.offset);
        return new Bounds(center, new Vector3(Mathf.Abs(size.x), Mathf.Abs(size.y), 0.1f));
    }

    private bool IsInsideChaseZone(float x)
    {
        if (!HasPatrolArea)
            return true;

        Bounds b = GetPatrolBounds();
        return x >= b.min.x - config.leashDistance && x <= b.max.x + config.leashDistance;
    }

    public Vector2 GetFlyGoal(Transform target, int side)
    {
        Collider2D col = target.GetComponent<Collider2D>();
        float feetY = col ? col.bounds.min.y : target.position.y;
        return new Vector2(target.position.x + side * config.hoverSideDistance, feetY + config.hoverHeight);
    }

    public float DistanceTo(Transform target)
    {
        Collider2D col = target.GetComponent<Collider2D>();
        Vector2 closest = col ? col.ClosestPoint(attackPoint.position) : (Vector2)target.position;
        return Vector2.Distance(closest, attackPoint.position);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(groundCheck.position, groundCheck.position + Vector3.down * config.groundCheckDistance);

        Gizmos.color = Color.blue;
        Vector3 dir = Vector3.right * enemy.FacingDirection;
        foreach (Transform check in wallChecks)
        {
            Gizmos.DrawLine(check.position, check.position + dir * config.wallCheckDistance);
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, config.chaseRange);

        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(attackPoint.position, config.meleeRange);

        if (patrolArea)
        {
            Bounds b = GetPatrolBounds();

            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(b.center, b.size);

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(b.center, new Vector3(b.size.x + config.leashDistance * 2, b.size.y, b.size.z));
        }
    }
}
