using UnityEngine;

public class DeathState : State
{
    protected override string AnimBoolName => "isDead";

    public DeathState(Enemy enemy) : base(enemy) { }

    public override void Enter()
    {
        base.Enter();
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }
}
