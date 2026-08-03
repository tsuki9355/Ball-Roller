using UnityEngine;
using UnityEngine.InputSystem;

public class LumiController : MonoBehaviour
{
    [Header("Components")]
    public Rigidbody2D rb2d;
    public Animator anim;
    

    [Header("Jump Variables")]
    public float jumpForce = 20f;
    
    [Range(0f, 1f)]
    public float jumpCutMultiplier = 0.35f;

    public float fallVelocityThreshold = -0.1f;

    [Range(0f, 1f)]
    public float airborneVelocityRatio = 0.2f;

    [Header("Jump Gravity Curve")]
    public float defaultGravity = 10.0f;
    public float ascendGravity = 6.0f;
    public float apexGravity = 2.0f;
    public float maxFallGravity = 15.0f;
    public float fallSpeedForMaxGravity = 13f;

    [Header("Animation")]
    public float airAnimationCrossfade = 0.1f;

    public bool JumpCutApplied { get; private set; }
    public bool ReachedAirborne { get; private set; }

    private PlayerControls controls;

    [Header("Movement Variables")]
    public float moveSpeed = 10f;
    public float dashSpeed = 28f;

    [Header("Collision")]
    public Transform groundCheck;
    public Transform wallCheck;
    public LayerMask groundLayer;

    public Vector2 MoveInput { get; private set; }
    public bool JumpPressed { get; private set; }
    public bool DashPressed { get; private set; }
    public bool JumpHeld { get; private set; }
    public bool IsHoldingJump => controls != null && controls.Player.Jump.IsPressed();
    
    public LumiStateMachine StateMachine { get; private set; }

    [Header("States")]
    public LumiIdleState IdleState { get; private set; }
    public LumiMoveState MoveState  { get; private set; }
    public LumiJumpState JumpState { get; private set; }
    public LumiAirborneState AirborneState { get; private set; }
    public LumiFallState FallState { get; private set; }
    public LumiDashState DashState { get; private set; }


    private void Awake()
    {   
        rb2d = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        controls = new PlayerControls();

        StateMachine = new LumiStateMachine();

        IdleState = new LumiIdleState(this, StateMachine);
        MoveState = new LumiMoveState(this, StateMachine);
        JumpState = new LumiJumpState(this, StateMachine);
        AirborneState = new LumiAirborneState(this, StateMachine);
        FallState = new LumiFallState(this, StateMachine);
        DashState = new LumiDashState(this, StateMachine);

    }

    private void OnEnable()
    {
        controls.Enable();

        controls.Player.Move.performed += OnMovePerformed;
        controls.Player.Move.canceled += OnMoveCanceled;
        controls.Player.Jump.performed += OnJumpPerformed;
        controls.Player.Jump.canceled += OnJumpCanceled;
        controls.Player.Dash.performed += OnDashPerformed;
    }

    private void OnDisable()
    {
        controls.Disable();

        controls.Player.Move.performed -= OnMovePerformed;
        controls.Player.Move.canceled -= OnMoveCanceled;
        controls.Player.Jump.performed -= OnJumpPerformed;
        controls.Player.Jump.canceled -= OnJumpCanceled;
        controls.Player.Dash.performed -= OnDashPerformed;
    }

    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        MoveInput = Vector2.zero;
    }

    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        JumpPressed = true;
        JumpHeld = true;
    }

    private void OnJumpCanceled(InputAction.CallbackContext context)
    {
        JumpHeld = false;
    }

    private void OnDashPerformed(InputAction.CallbackContext context)
    {
        DashPressed = true;
    }   

    private void Start()
    {
        StateMachine.Initialize(IdleState);
    }

    private void Update()
    {
        StateMachine.CurrentState.LogicUpdate();

        UpdateGravity();

        JumpPressed = false;
        DashPressed = false;
    }

    private void UpdateGravity()
    {
        bool inFloatyArc = ReachedAirborne &&
            (StateMachine.CurrentState == JumpState ||
             StateMachine.CurrentState == AirborneState ||
             StateMachine.CurrentState == FallState);

        if (!inFloatyArc)
        {
            rb2d.gravityScale = defaultGravity;
            return;
        }

        if (rb2d.linearVelocityY >= 0f)
        {
            float t = Mathf.InverseLerp(jumpForce, 0f, rb2d.linearVelocityY);
            rb2d.gravityScale = Mathf.Lerp(ascendGravity, apexGravity, t);
        }
        else
        {
            float t = Mathf.InverseLerp(0f, -fallSpeedForMaxGravity, rb2d.linearVelocityY);
            rb2d.gravityScale = Mathf.Lerp(apexGravity, maxFallGravity, t);
        }
    }

    private void FixedUpdate()
    {
        StateMachine.CurrentState.PhysicsUpdate();
    }

    public void CheckFlip()
    {
        if (MoveInput.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1); 
        }
        else if (MoveInput.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    public bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }

    public bool IsTouchingWall()
    {
        return Physics2D.OverlapCircle(wallCheck.position, 0.2f, groundLayer);
    }

    public void BeginJump()
    {
        JumpCutApplied = false;
        ReachedAirborne = false;
        rb2d.linearVelocity = new Vector2(rb2d.linearVelocityX, jumpForce);
    }

    public void MarkAirborneReached()
    {
        ReachedAirborne = true;
    }

    public void TryApplyJumpCut()
    {
        if (JumpCutApplied)
        {
            return;
        }

        if (JumpHeld)
        {
            return;
        }

        if (rb2d.linearVelocityY <= 0.05f)
        {
            return;
        }

        rb2d.linearVelocity = new Vector2(rb2d.linearVelocityX, rb2d.linearVelocityY * jumpCutMultiplier);
        JumpCutApplied = true;
    }
}
