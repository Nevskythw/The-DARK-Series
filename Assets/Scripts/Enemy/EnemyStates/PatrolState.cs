using UnityEngine;

public class PatrolState : State
{
    protected override string AnimBoolName => "isWalking";
    public PatrolState(Enemy enemy) : base(enemy) { }

    public override void FixedUpdate()
    {
        if (senses.GetChaseTarget())
        {
            stateMachine.ChangeState(new ChaseState(enemy));
            return;
        }

        if (senses.HasPatrolArea)
        {
            float x = enemy.transform.position.x;

            if ((x >= senses.PatrolMaxX && enemy.FacingDirection == 1) ||
                (x <= senses.PatrolMinX && enemy.FacingDirection == -1))
            {
                enemy.Flip();
                return;
            }
        }

        if (senses.IsHittingWall() || senses.IsAtCliff())
        {
            enemy.Flip();
            return;
        }

        rb.linearVelocity = new Vector2(config.patrolSpeed * enemy.FacingDirection, rb.linearVelocity.y);
    }
}
