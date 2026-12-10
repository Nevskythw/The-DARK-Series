using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [NonSerialized] public PlayerState currentState;

    [NonSerialized] public PlayerIdleState idleState;
    [NonSerialized] public PlayerJumpState jumpState;
    [NonSerialized] public PlayerMoveState moveState;
    [NonSerialized] public PlayerDamagedState damagedState;
    [NonSerialized] public PlayerDeathState deathState;
    [NonSerialized] public PlayerRollState rollState;
    [NonSerialized] public PlayerAttackState attackState;
    [NonSerialized] public PlayerWallJumpState wallJumpState;
    [NonSerialized] public PlayerWallSlideState wallSlideState;

    [Header("Core Components")]
    public Combat combat;
    public Damage damage;

    [Header("Components")]
    public Rigidbody2D rb;
    public PlayerInput playerInput;
    public Animator anim;
    public CapsuleCollider2D playerCollider;

    [Header("Movement Variables")]
    public float walkSpeed;
    public float runSpeed;
    public float jumpForce;
    public float jumpCutMultiplier;
    public float normalGravity;
    public float jumpGravity;
    public float fallGravity;

    public int facingDirection = 1;

    // Inputs
    public Vector2 moveInput;
    public bool runPressed;
    public bool jumpPressed;
    public bool jumpReleased;
    public bool attackPressed;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask groundLayer;
    public bool isGrounded;

    [Header("Wall Check")]
    public Transform wallCheck;
    public float wallCheckRadius = .15f;
    public LayerMask wallLayer;
    public bool isTouchingWall;

    [Header("Roll Settings")]
    public float rollDuration = .5f;
    public float rollSpeed = 7;
    public float rollStopDuration = .15f;

    [Header("Camera")]
    public CinemachinePositionComposer cameraComposer;
    public float cameraOffsetX = 1f;
    public float cameraOffsetSmoothTime = 0.5f;
    private float fallSpeedYDampingChangeThreshold;

    private float targetCameraOffsetX;

    private void Awake()
    {
        idleState = new PlayerIdleState(this);
        jumpState = new PlayerJumpState(this);
        moveState = new PlayerMoveState(this);
        damagedState = new PlayerDamagedState(this);
        deathState = new PlayerDeathState(this);
        rollState = new PlayerRollState(this);
        attackState = new PlayerAttackState(this);
        wallJumpState = new PlayerWallJumpState(this);
        wallSlideState = new PlayerWallSlideState(this);
    }

    private void Start()
    {
        rb.gravityScale = normalGravity;

        ChangeState(idleState);

        targetCameraOffsetX = cameraOffsetX * facingDirection;

        fallSpeedYDampingChangeThreshold = CameraManager.instance.fallSpeedYDampingChangeThreshold;
    }

    private void Update()
    {
        currentState.Update();

        if(currentState.CanFlip)
            Flip();

        HandleAnimations();

        HandleCameraOffset();

        if (rb.linearVelocity.y < fallSpeedYDampingChangeThreshold && !CameraManager.instance.IsLerpingYDamping && !CameraManager.instance.LerpedFromPlayerFalling)
        {
            CameraManager.instance.LerpYDamping(true);
        }

        if (rb.linearVelocity.y >= 0 && !CameraManager.instance.IsLerpingYDamping && CameraManager.instance.LerpedFromPlayerFalling)
        {
            CameraManager.instance.LerpedFromPlayerFalling = false;

            CameraManager.instance.LerpYDamping(false);
        }
    }

    private void FixedUpdate()
    {
        currentState.FixedUpdate();

        CheckGrounded();
        CheckForWalls();
    }

    public void ChangeState(PlayerState newState)
    {
        if(currentState != null)
            currentState.Exit();

        currentState = newState;
        currentState.Enter();
    }

    public void ApplyVariableGravity()
    {
        if (rb.linearVelocity.y < -.1f)
            rb.gravityScale = fallGravity;

        else if (rb.linearVelocity.y > .1f)
            rb.gravityScale = jumpGravity;

        else
            rb.gravityScale = normalGravity;
    }

    void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    void CheckForWalls()
    {
        isTouchingWall = Physics2D.OverlapCircle(wallCheck.position, wallCheckRadius, wallLayer);
    }

    void HandleAnimations()
    {
        anim.SetBool("isGrounded", isGrounded);

        anim.SetFloat("yVelocity", rb.linearVelocity.y);
    }

    void Flip()
    {
        if (moveInput.x > .1f)
        {
            facingDirection = 1;
            targetCameraOffsetX = cameraOffsetX;
        }

        else if (moveInput.x < -.1f)
        {
            facingDirection = -1;
            targetCameraOffsetX = -cameraOffsetX;
        }

        transform.localScale = new Vector3(facingDirection, 1, 1);
    }

    void HandleCameraOffset()
    {
        Vector3 currentOffset = cameraComposer.TargetOffset;

        currentOffset.x = Mathf.Lerp(
            currentOffset.x,
            targetCameraOffsetX,
            Time.deltaTime / cameraOffsetSmoothTime
        );

        cameraComposer.TargetOffset = currentOffset;
    }

    public void AttackAnimationFinished()
    {
        currentState.AttackAnimationFinished();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnRun(InputValue value)
    {
        runPressed = value.isPressed;
    }

    public void OnAttack(InputValue value)
    {
        attackPressed = value.isPressed;
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            if(isGrounded || isTouchingWall)
                jumpPressed = true;

            jumpReleased = false;
        }
        else
        {
            jumpReleased = true;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(wallCheck.position, wallCheckRadius);
    }
}
