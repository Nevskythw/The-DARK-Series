using UnityEngine;

public class FlyChaseState : State
{
    private Transform target;
    private int side; // 1 = wasp hovers on the player's right, -1 = on the left

    public FlyChaseState(Enemy enemy) : base(enemy) { }

    public override void Enter()
    {
        base.Enter();

        target = senses.GetChaseTarget();
        side = target && enemy.transform.position.x < target.position.x ? -1 : 1;
    }

    public override void FixedUpdate()
    {
        target = senses.GetChaseTarget();

        if (!target)
        {
            stateMachine.ChangeState(enemy.GetIdleState());
            return;
        }

        enemy.FaceTarget(target);

        if (combat.CanMeleeAttack() && senses.DistanceTo(target) <= config.attackStartRange)
        {
            stateMachine.ChangeState(new FlyAttackState(enemy));
            return;
        }

        Vector2 goal = senses.GetFlyGoal(target, side);
        Vector2 toGoal = goal - rb.position;

        Vector2 desired = toGoal.magnitude > config.arriveRadius
            ? toGoal.normalized * config.chaseSpeed
            : Vector2.zero;

        rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, desired, config.flyAcceleration * Time.fixedDeltaTime);
    }

    public override void Exit()
    {
        base.Exit();
        rb.linearVelocity = Vector2.zero;
    }
}
