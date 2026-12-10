using UnityEngine;

public class PlayerIdleState : PlayerState
{
    public PlayerIdleState (Player player) : base (player) { }

    public override void Enter()
    {
        base.Enter();

        anim.SetBool("isIdle", true);
    }

    public override void Update()
    {
        base.Update();

        if (AttackPressed && combat.CanAttack)
            player.ChangeState(player.attackState);

        else if (JumpPressed)
        {
            JumpPressed = false;
            player.ChangeState(player.jumpState);
        }

        else if (Mathf.Abs(MoveInput.x) > .1f)
        {
            player.ChangeState(player.moveState);
        }
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    public override void Exit()
    {
        base.Exit();

        anim.SetBool("isIdle", false);
    }
}
