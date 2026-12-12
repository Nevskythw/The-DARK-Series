using UnityEngine;

public class FlyAttackState : State
{
    protected override string AnimBoolName => "isAttacking";

    private Vector2 lungeDirection;
    private float timer;

    public FlyAttackState(Enemy enemy) : base(enemy) { }

    public override void Enter()
    {
        base.Enter();

        rb.linearVelocity = Vector2.zero;
        timer = 0;

        Transform target = senses.GetChaseTarget();
        if (target)
        {
            enemy.FaceTarget(target);

            Collider2D col = target.GetComponent<Collider2D>();
            Vector2 aim = col ? (Vector2)col.bounds.center : (Vector2)target.position;
            lungeDirection = (aim - rb.position).normalized;
        }
        else
        {
            lungeDirection = Vector2.right * enemy.FacingDirection;
        }
    }

    public override void FixedUpdate()
    {
        timer += Time.fixedDeltaTime;

        bool lunging = timer >= config.lungeDelay && timer < config.lungeDelay + config.lungeDuration;
        rb.linearVelocity = lunging ? lungeDirection * config.lungeSpeed : Vector2.zero;
    }

    public override void OnAnimationFinished()
    {
        stateMachine.ChangeState(new FlyChaseState(enemy));
    }
}
