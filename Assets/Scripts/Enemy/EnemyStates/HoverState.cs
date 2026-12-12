using UnityEngine;

public class HoverState : State
{
    public HoverState(Enemy enemy) : base(enemy) { }

    public override void FixedUpdate()
    {
        if (senses.GetChaseTarget())
        {
            stateMachine.ChangeState(new FlyChaseState(enemy));
            return;
        }

        rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, Vector2.zero, config.flyAcceleration * Time.fixedDeltaTime);
    }
}
