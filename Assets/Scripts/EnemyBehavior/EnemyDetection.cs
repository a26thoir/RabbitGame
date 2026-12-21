using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;


public class EnemyDetection : MonoBehaviour
{
    
    private enum EnemyStates
    {
        Idle,
        Patrol,
        Detect,
        Attack
    }
    
    [Header("Components")]
    [Tooltip("This is where you insert the player/object you want detected")] [SerializeField]
    private GameObject player;

    [Header("Offsets")]
    [Tooltip("This is the offset how far ahead the raycast should check for ground")] [SerializeField]
    private float raycastOffset;

    [Tooltip("This is how far down the raycast will check for ground")] [SerializeField]
    private float rayDistance;

    [Tooltip("This is the speed in the patrol state")] [SerializeField]
    public float patrolSpeed = 2.0f;

    [Tooltip("This is the HuntSpeed of the enemy")] [SerializeField]
    private float huntSpeed = 8.0f;

    [Tooltip("Insert which way the sprite is facing at default (-1 = left, 1 = right) NEVER 0")] [SerializeField]
    private int direction;
    
    private Vector2 directionVector;

    [SerializeField] private Transform groundCheck;

    [SerializeField] private float groundCheckDistance = 0.1f;

    [SerializeField] private float wallRaycastCheckDistance = 0.6f;

    [SerializeField] private float jumpRayCheckDistance = 1.5f;

    [Header("Detection Variables")]
    [Tooltip("This is the object in which is the ¨vision¨ for the enemy(usually a cone or box)")] [SerializeField]
    private GameObject detectionZone;

    [SerializeField] private float outerDetectionRadius;

    [FormerlySerializedAs("test")] [SerializeField] private Transform eyePosition;

    [Header("Scripts")]
    [SerializeField] public DetectionZone attackDetection;

    [SerializeField] public EnemyAttack attackScript;

    [SerializeField] public Animator animator;

    public bool HasTarget { get; set; } = false;

    //private Collider2D currenthitbox;

    //private Collider2D idleHitBox;

    //private Collider2D runHitBox;

    [SerializeField] private float jumpForce = 2.0f;
    [SerializeField] private bool canJump = false;

    [SerializeField] private float playerBelowOffset = 0.5f;

    private Vector3 lastKnownPosition = Vector3.zero;

    private Rigidbody2D enemyBody;

    [Header("RÖR DU DÖR DU")]
    [SerializeField] public bool isGrounded = true;

    public bool isJumping;

    private float idleTimer = 2.0f;

    private float detectionholdupTime = 1.0f;

    private float huntTime = 4.0f;

    private bool spotted;

    private float idleToPatroltimer;

    private EnemyStates currentstate;

    private float currentspeed;

    private bool shouldJump;

    private bool shouldStop;

    private bool playerRaycast;

    private bool playerDetected;

    private bool patrolRaycast;

    private bool changeDirection;

    private bool jumpCheckActive;

    public bool isAttacking = false;


    private void Awake()
    {
        enemyBody = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        currentstate = EnemyStates.Patrol;

        /*foreach (var detectBox in player.GetComponentsInChildren<Collider2D>(true))
        {
            if (detectBox.name == "IdleBox")
            {
                idleHitBox = detectBox;
            }
            else if (detectBox.name == "RunBox")
            {
                runHitBox = detectBox;
            }
        }*/
    }

    public void Move(float speed)
    {
        currentspeed = speed;

        if (currentstate != EnemyStates.Patrol && speed == 0)
        {
            shouldStop = true;
        }
        else shouldStop = false;
    }

    public void RaycastPlayer(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Vector2 rayOrigin = new Vector2(eyePosition.position.x, eyePosition.position.y);

            Vector2 rayDir = ((Vector2)player.transform.position - rayOrigin).normalized;

            float playerDistance = Vector2.Distance(rayOrigin, other.transform.position);

            RaycastHit2D rayHit = Physics2D.Raycast(rayOrigin, rayDir, playerDistance,
                LayerMask.GetMask("Ground"));

            Debug.DrawRay(rayOrigin, rayDir * playerDistance, rayHit.collider ? Color.green : Color.red);

            if (!rayHit.collider)
            {
                spotted = true;
                lastKnownPosition = player.transform.position;
                ChangeState(EnemyStates.Detect);
            }
            else spotted = false;
        }
    }

    void Attack()
    {
        
        if (!isAttacking)
        {
            isAttacking = true;
            
            attackScript.TryAttackPlayer();
            
        }
        
        Debug.Log(isAttacking);
    }

    public void ContinueHunt()
    {
        ChangeState(EnemyStates.Detect);
    }


    private void ChangeState(EnemyStates nextState)
    {
        if (nextState != currentstate)
        {
            currentstate = nextState;

            if (nextState == EnemyStates.Idle)
            {
                idleTimer = 1.5f;
            }
        }
    }
    
    
    void OnTriggerStay2D(Collider2D other)
    {
        RaycastPlayer(other);
    }

    void FollowPlayerDirection()
    {
        if (Vector3.Distance(player.transform.position, transform.position) <= outerDetectionRadius
            && detectionholdupTime <= 0)
        {
            if (playerDetected)
            {
                if (MathF.Abs(lastKnownPosition.x - transform.position.x) > 0.2f && !isJumping && isGrounded)
                {
                    directionVector = new Vector2(lastKnownPosition.x - transform.position.x, 0).normalized;
                    direction = directionVector.x > 0 ? 1 : -1;
                }
            }
            else
            {
                if (MathF.Abs(lastKnownPosition.x - transform.position.x) > 0.2f && !isJumping && isGrounded)
                {
                    directionVector = new Vector2(lastKnownPosition.x - transform.position.x, 0).normalized;
                    direction = directionVector.x > 0 ? 1 : -1;
                }
            }
        }
        else if (detectionholdupTime <= 0)
        {
            if (MathF.Abs(lastKnownPosition.x - transform.position.x) > 0.2f && (!isJumping && isGrounded))
            {
                directionVector = new Vector2(lastKnownPosition.x - transform.position.x, 0).normalized;
                direction = directionVector.x > 0 ? 1 : -1;
            }
        }
    }
    
    
    private void Detect()
    {
        detectionholdupTime -= Time.deltaTime;

        float distanceToPlayer = Vector3.Distance(player.transform.position, transform.position);

        bool playerinRange = distanceToPlayer <= outerDetectionRadius;
        
        if (detectionholdupTime >= 0)
        {
            if (playerinRange)
            {
                lastKnownPosition = player.transform.position;
            }
            Move(0);
            animator.SetBool("isDetect", true);
            return;
        }
        animator.SetBool("isDetect", false);
        animator.SetBool("isHunt", true);
        
        playerRaycast = true;

        if (playerinRange && playerDetected)
        {
            lastKnownPosition = player.transform.position;

            huntTime = 2.0f;
        }
        
        HasTarget = attackDetection.collidersDetected.Count > 0;
        
        if (HasTarget && playerDetected)
        {
            Move(0);
            detectionholdupTime = 0;
            ChangeState(EnemyStates.Attack);
            return;
        }
        
        if (Mathf.Abs(lastKnownPosition.x - transform.position.x) > 0.2f && !isAttacking)
        {
            Move(huntSpeed);
            jumpCheckActive = true;
        }
        else if (!isJumping && isGrounded && !isAttacking)
        {
            Move(0);
            jumpCheckActive = false;
        }

        if (!playerDetected || !playerinRange)
        {
            huntTime -= Time.deltaTime;
        }

        if (huntTime <= 0 && isGrounded && !isJumping)
        {
            jumpCheckActive = false;
            shouldJump = false;
            playerRaycast = false;
            
            Move(0);
            
            Debug.Log("not detected"); 
            
            spotted = false;
            HasTarget = false;
            ChangeState(EnemyStates.Idle);
        }
    }
    
    
    private void Idle()
    {
        idleTimer -= Time.deltaTime;
        
        animator.SetBool("isIdle", true);

        Move(0);

        if (idleTimer <= 0)
        {
            if (raycastOffset < 0.1 && raycastOffset > 0) idleToPatroltimer = 1.0f;
            ChangeState(EnemyStates.Patrol);
        }

        if (spotted) ChangeState(EnemyStates.Detect);
    }

    private void Patrol()
    {
        if (raycastOffset < 0.1 && raycastOffset > 0) idleToPatroltimer -= Time.deltaTime;

        patrolRaycast = true;
        
        animator.SetBool("isPatrol", true);
        
        if (idleToPatroltimer <= 0 || (raycastOffset < 0.1 && raycastOffset > 0))
        {
            if (changeDirection)
            {
                direction *= -1;
                ChangeState(EnemyStates.Idle);
            }
        }

        Move(patrolSpeed);

        if (spotted)
        {
            patrolRaycast = false;
            ChangeState(EnemyStates.Detect);
        }
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.Raycast(groundCheck.position + new Vector3(1.4f,0), Vector2.down, groundCheckDistance,
            LayerMask.GetMask("Ground")) 
                      || 
                      Physics2D.Raycast(groundCheck.position - new Vector3(1.4f,0), Vector2.down, groundCheckDistance, 
                          LayerMask.GetMask("Ground"))
                      || Physics2D.Raycast(groundCheck.position + new Vector3(0.1f,0), Vector2.down, groundCheckDistance, LayerMask.GetMask("Ground"));
        
        Debug.DrawRay(groundCheck.position + new Vector3(1.4f,0), Vector2.down * groundCheckDistance, isGrounded ? Color.green : Color.red);
        Debug.DrawRay(groundCheck.position - new Vector3(1.4f,0), Vector2.down * groundCheckDistance,isGrounded ? Color.green : Color.red);
        Debug.DrawRay(groundCheck.position + new Vector3(0.1f,0), Vector2.down * groundCheckDistance, isGrounded ? Color.green :  Color.red);
        
        
        animator.SetBool("isGrounded", isGrounded);
        
        if (patrolRaycast)
        {
            Vector2 rayWallOrigin = eyePosition.position;
            Vector2 wallDirection = direction * Vector2.right;
            RaycastHit2D rayHitWall =
                Physics2D.Raycast(rayWallOrigin, wallDirection,wallRaycastCheckDistance , LayerMask.GetMask("Ground"));
            
            Vector2 rayOrigin = (Vector2)transform.position + new Vector2(direction * raycastOffset, 0.3f);
            RaycastHit2D rayHit = Physics2D.Raycast(rayOrigin, Vector2.down, rayDistance, LayerMask.GetMask("Ground"));

            Debug.DrawRay(rayOrigin, Vector2.down * rayDistance, rayHit.collider ? Color.green : Color.red);
            Debug.DrawRay(rayWallOrigin, wallDirection * wallRaycastCheckDistance, rayHitWall.collider ? Color.green : Color.red );
            if (!rayHit.collider || rayHitWall.collider)
            {
                changeDirection = true;
            }
            else
            {
                changeDirection = false;
            }
        }
        
        if (playerRaycast)
        {
            Vector2 rayOrigin = new Vector2(eyePosition.position.x, eyePosition.position.y);

            Vector2 rayDir = ((Vector2)player.transform.position - rayOrigin).normalized;

            float playerDistance = Vector2.Distance(rayOrigin, player.transform.position);

            RaycastHit2D rayHit = Physics2D.Raycast(rayOrigin, rayDir, playerDistance,
                LayerMask.GetMask("Ground"));

            Debug.DrawRay(rayOrigin, rayDir * playerDistance, rayHit.collider ? Color.green : Color.red);

            if (!rayHit.collider)
            {
                playerDetected = true;
            }
            else
            {
                playerDetected = false;
            }
        }
        
        FollowPlayerDirection();
        
        Vector3 scale = transform.localScale;

        if (MathF.Sign(scale.x) == direction)
        {
            scale.x *= -1;
            transform.localScale = scale;
        }
        
        if (isGrounded)
        {
            isJumping = false;
        }

        if (canJump && jumpCheckActive && !isJumping && isGrounded)
        {
            Vector2 rayOrigin = (Vector2)eyePosition.position;

            RaycastHit2D wallCheck =
                Physics2D.Raycast(rayOrigin, Vector3.right * direction, 2f, LayerMask.GetMask("Ground"));

            Debug.DrawRay(rayOrigin, (Vector3.right * direction) * 2f, wallCheck.collider ? Color.green : Color.red);
            
            Vector2 eyeOrigin = new Vector2(eyePosition.position.x + direction * 0.3f, eyePosition.position.y);

            Vector2 rayDir = new Vector2(direction, -1.5f).normalized;

            RaycastHit2D noGround = Physics2D.Raycast(eyeOrigin, rayDir, jumpRayCheckDistance, LayerMask.GetMask("Ground"));
        
            Debug.DrawRay(eyeOrigin, rayDir * jumpRayCheckDistance, noGround.collider ? Color.green : Color.red);

            shouldJump = !noGround.collider || wallCheck.collider;
        }

        bool wasPlayerBelow = lastKnownPosition.y < transform.position.y - playerBelowOffset;

        if (wasPlayerBelow) shouldJump = false;
        if (!jumpCheckActive)
        {
            shouldJump = false;
        }
        
        // Movement
        enemyBody.linearVelocity = !shouldStop
            ? new Vector2(direction * currentspeed, enemyBody.linearVelocityY)
            : new Vector2(0, enemyBody.linearVelocity.y);
        //Jump
        if (canJump && shouldJump && isGrounded && !isJumping)
        {
            directionVector = new Vector2(lastKnownPosition.x - transform.position.x, 0).normalized;
            if (Mathf.Approximately(directionVector.x, direction) && !isAttacking)
            {
                enemyBody.linearVelocity = new Vector2(enemyBody.linearVelocity.x, 0f);
                enemyBody.AddForce(
                    Vector2.up * jumpForce,
                    ForceMode2D.Impulse
                );
                
                isJumping = true;
                shouldJump = false;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        //currenthitbox = runHitBox.isActiveAndEnabled ? runHitBox : idleHitBox;
        
        // Statecheck of the enemy, easy to add new functions and states
        switch (currentstate)
        {
            case EnemyStates.Idle:
                animator.SetBool("isPatrol", false);
                animator.SetBool("isHunt", false);
                animator.SetBool("isDetect", false);
                detectionholdupTime = 1.0f;
                huntTime = 2.0f;
                Idle();
                break;

            case EnemyStates.Patrol:
                animator.SetBool("isIdle", false);
                animator.SetBool("isHunt", false);
                animator.SetBool("isDetect", false);
                detectionholdupTime = 1.0f;
                huntTime = 2.0f;
                Patrol();
                break;

            case EnemyStates.Detect:
                animator.SetBool("isPatrol", false);
                animator.SetBool("isIdle", false);
                Detect();
                break;
            
            case EnemyStates.Attack:
                animator.SetBool("isPatrol", false);
                animator.SetBool("isHunt", false);
                animator.SetBool("isDetect", false);
                Attack();
                break;
                
        }
    }
}