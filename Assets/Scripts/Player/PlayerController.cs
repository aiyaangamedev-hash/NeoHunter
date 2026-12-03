using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private SpriteRenderer PlayerSprite;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;
    

    [Header("Aim&Shoot")]
    [SerializeField] private Transform gunpivot;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private GameObject BulletPrefab;
    [SerializeField] private Animator gunAnimator;
    [SerializeField] private SpriteRenderer gunSprite;

    [Header("AttackCollider")]
    [SerializeField] private Collider2D upCollider;
    [SerializeField] private Collider2D downCollider;
    [SerializeField] private Collider2D rightCollider;
    [SerializeField] private Collider2D leftCollider;
    
    public Animator Animator { get; private set; }
    public Rigidbody2D RB { get; private set; }

    public Vector2 MoveInput { get; private set; }
    public string FacingDirection { get; private set; } = "Down";

    public bool DashPressed { get; private set; }
    public bool AttackPressed { get; private set; }
    public bool AimPressed { get; private set; }

    public float MoveSpeed => moveSpeed;
    public float DashSpeed => dashSpeed;
    public float DashDuration => dashDuration;

    private bool canDash = true;
    public bool CanDash => canDash;

    private string currentGunAnimation;

    public SpriteRenderer GunSprite => gunSprite;

    private StateMachine stateMachine;

    // Movement States
    public IdleState IdleState { get; private set; }
    public RunState RunState { get; private set; }
    public DashState DashState { get; private set; }

    // Combo States
    public MeleeEntryState MeelEntryState { get; private set; }
    public GroundEntry GroundEntry { get; private set; }
    public GroundFinisher GroundFinisher { get; private set; }

    //GunStates
    public GunState GunState { get; private set; }

    private void Awake()
    {
        Animator = GetComponent<Animator>();
        RB = GetComponent<Rigidbody2D>();

        stateMachine = new StateMachine();

        // Movement States
        IdleState = new IdleState(this, stateMachine);
        RunState = new RunState(this, stateMachine);
        DashState = new DashState(this, stateMachine);

        // Combo States
        MeelEntryState = new MeleeEntryState(this, stateMachine);
        GroundEntry = new GroundEntry(this, stateMachine);
        GroundFinisher = new GroundFinisher(this, stateMachine);

        //GunState
        GunState = new GunState(this, stateMachine);
    }

    private void Start()
    {
        gunSprite.enabled = false;
        stateMachine.Initialize(IdleState);

        upCollider.enabled = false;
        downCollider.enabled = false;
        rightCollider.enabled = false;
        leftCollider.enabled = false;
    }

    private void Update()
    {
        MoveInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        DashPressed = Input.GetKeyDown(KeyCode.Space);
        AttackPressed = Input.GetMouseButtonDown(0);
        AimPressed = Input.GetKey(KeyCode.LeftShift);

        stateMachine.CurrentState.LogicUpdate();

        
    }

    private void FixedUpdate()
    {
        stateMachine.CurrentState.PhysicsUpdate();
    }

    public void Move(Vector2 direction, float speed)
    {
        RB.linearVelocity = direction.normalized * speed;
    }

    public void SetFacingDirection(Vector2 direction)
    {
        if (direction == Vector2.zero)
            return;

        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            FacingDirection = direction.x > 0 ? "Right" : "Left";
        }
        else
        {
            FacingDirection = direction.y > 0 ? "Up" : "Down";
        }
    }

    public Vector2 GetFacingVector()
    {
        switch (FacingDirection)
        {
            case "Up":
                return Vector2.up;

            case "Down":
                return Vector2.down;

            case "Left":
                return Vector2.left;

            case "Right":
                return Vector2.right;

            default:
                return Vector2.down;
        }
    }

    public void StartDashCooldown()
    {
        canDash = false;
        Invoke(nameof(ResetDash), dashCooldown);
    }

    private void ResetDash()
    {
        canDash = true;
    }

    public void AimGun()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f;

        Vector3 aimDirection = (mousePosition - gunpivot.position).normalized;
        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x)*Mathf.Rad2Deg;
        gunpivot.eulerAngles = new Vector3(0,0,angle);

        if (angle >= -45 && angle < 45)
           {
            if (currentGunAnimation != "Gun_right"){
                currentGunAnimation = "Gun_right";
                Animator.Play(currentGunAnimation);
                
            }
           }
        else if (angle >= 45 && angle < 135)
           {
            if (currentGunAnimation != "Gun_up"){
                currentGunAnimation = "Gun_up";
                Animator.Play(currentGunAnimation);
                
            }
           }
        else if (angle >= 135 || angle < -135)
           {
            if (currentGunAnimation != "Idle_Left"){
                currentGunAnimation = "Idle_Left";
                Animator.Play(currentGunAnimation);
                
            }
           }
        else
           {
            if (currentGunAnimation != "Gun_down")
            {
                 currentGunAnimation = "Gun_down";
                 Animator.Play(currentGunAnimation);
                 
            }
           }

        if ((angle >= 45 && angle < 135) || (angle >= 135 || angle < -135) )
        {
            // Up, Left
           gunSprite.sortingOrder = PlayerSprite.sortingOrder - 1;
        }
        else
        {
            // Right, Down
           gunSprite.sortingOrder = PlayerSprite.sortingOrder + 1;
        }        




    }

    public void Shoot(){

        gunAnimator.SetTrigger("FIRE");

        Instantiate(
        BulletPrefab,
        spawnPoint.position,
        gunpivot.rotation
    );

    }

     public void EnableAttackColliderEvent()
    {
    // Disable all colliders first
        upCollider.enabled = false;
        downCollider.enabled = false;
        leftCollider.enabled = false;
        rightCollider.enabled = false;

    // Enable the correct one
        switch (FacingDirection)
        {
            case "Up":
                upCollider.enabled = true;
                break;

            case "Down":
                downCollider.enabled = true;
                break;

            case "Left":
                leftCollider.enabled = true;
                break;

            case "Right":
                rightCollider.enabled = true;
                break;
        }
    }
    

    public void DisableAttackColliderEvent()
    {
        upCollider.enabled = false;
        downCollider.enabled = false;
        leftCollider.enabled = false;
        rightCollider.enabled = false;

    }
}
