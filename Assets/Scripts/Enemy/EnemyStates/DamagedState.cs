using UnityEngine;

public class DamagedState : State
{
    protected override string AnimBoolName => "isDamaged";

    private float knockbackVelocity;
    private float knockbackDuration;

    public DamagedState(Enemy enemy, int knockbackDir) : base(enemy)
    {
        knockbackVelocity = knockbackDir * config.knockbackForce;
    }

    public override void Enter()
    {
        base.Enter();

        knockbackDuration = config.knockbackDuration;
        float y = config.knockbackUpForce > 0 ? config.knockbackUpForce : rb.linearVelocity.y;
        rb.linearVelocity = new Vector2(knockbackVelocity, y);
    }

    public override void FixedUpdate()
    {
        knockbackDuration -= Time.fixedDeltaTime;
        if (knockbackDuration <= 0)
        {
            rb.linearVelocity = enemy.IsFlying ? Vector2.zero : new Vector2(0, rb.linearVelocity.y);

            if (enemy.IsFlying || !senses.IsAtCliff())
                stateMachine.ChangeState(enemy.GetIdleState());
        }
    }
}
