using UnityEngine;

public class PlayerRollState : PlayerState
{
    private float rollTimer;
    private float rollStopTimer;

    public override bool CanFlip => false;

    public PlayerRollState (Player player) : base(player) { }

    public override void Enter()
    {
        base.Enter();

        rollTimer = player.rollDuration;
        rollStopTimer = 0;

        anim.SetBool("isRolling", true);
    }

    public override void Update()
    {
        base.Update();

        if (JumpPressed)
            player.ChangeState(player.jumpState);

        else if (rollTimer > 0)
            rollTimer -= Time.deltaTime;

        else if (rollStopTimer <= 0)
            rollStopTimer = player.rollStopDuration;

        else
        {
            rollStopTimer -= Time.deltaTime;

            if (rollStopTimer <= 0)
                player.ChangeState(player.idleState);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (rollTimer > 0)
            rb.linearVelocity = new Vector2(player.rollSpeed * player.facingDirection, rb.linearVelocity.y);
        else
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    public override void Exit()
    {
        base.Exit();

        anim.SetBool("isRolling", false);
    }
}
