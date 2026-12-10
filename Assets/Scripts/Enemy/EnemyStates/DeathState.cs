using UnityEngine;

public class DeathState : State
{
    protected override string AnimBoolName => "isDead";

    private float knockbackVelocity;
    private float knockbackTimer;
    private bool knockbackFinished;

    public DeathState(Enemy enemy, int knockbackDir) : base(enemy)
    {
        knockbackVelocity = knockbackDir * config.knockbackForce;
    }

    public override void Enter()
    {
        base.Enter();

        knockbackTimer = config.knockbackDuration;
        rb.linearVelocity = new Vector2(knockbackVelocity, rb.linearVelocity.y);
    }

    public override void FixedUpdate()
    {
        if (knockbackFinished)
            return;

        knockbackTimer -= Time.fixedDeltaTime;

        if (knockbackTimer <= 0)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            knockbackFinished = true;
        }
    }
}
