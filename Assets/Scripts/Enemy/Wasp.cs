using UnityEngine;

public class Wasp : Enemy
{
    public override bool IsFlying => true;
    public override State GetInitialState() => new HoverState(this);
    public override State GetIdleState() => new HoverState(this);

    protected override void Awake()
    {
        base.Awake();
        RB.gravityScale = 0;
    }
}
