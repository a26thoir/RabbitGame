
using UnityEngine;


public class EnemyDetection : MonoBehaviour
{
    [Tooltip("This is where you insert the player/object you want detected")] [SerializeField]
    private GameObject player;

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


    [Tooltip("This is the object in which is the ¨vision¨ for the enemy(usually a cone or box)")] [SerializeField]
    private GameObject detectionZone;

    [SerializeField] private float outerDetectionRadius;

    [SerializeField] private Transform test;

    private Collider2D currenthitbox;

    private Collider2D idleHitBox;

    private Collider2D runHitBox;

    [SerializeField] private float jumpForce = 2.0f;

    private Vector3 lastKnownPosition = Vector3.zero;

    private Rigidbody2D enemyBody;

    private bool isGrounded = true;

    private bool isJumping;

    private float idleTimer = 2.0f;

    private float detectionholdupTime = 1.0f;

    private float huntTime = 2.0f;

    private bool spotted;

    private float idleToPatroltimer;


    private EnemyStates currentstate = EnemyStates.Patrol;

    void Start()
    {
        enemyBody = GetComponent<Rigidbody2D>();

        foreach (var detectBox in player.GetComponentsInChildren<Collider2D>(true))
        {
            if (detectBox.name == "IdleBox")
            {
                idleHitBox = detectBox;
            }
            else if (detectBox.name == "RunBox")
            {
                runHitBox = detectBox;
            }
        }
    }

    


    private void Detect()
    {
        detectionholdupTime -= Time.deltaTime;

        if (Vector3.Distance(player.transform.position, this.transform.position) <= outerDetectionRadius
            && detectionholdupTime <= 0)
        {
            
            Vector2 rayOrigin = new Vector2(test.position.x, test.position.y);

            Vector2 rayDir = (player.transform.position - detectionZone.transform.position).normalized;

            float rayDistance = Vector2.Distance(rayOrigin, player.transform.position);

            RaycastHit2D rayHit = Physics2D.Raycast(rayOrigin, rayDir, rayDistance,
                LayerMask.GetMask("Ground"));

            Debug.DrawRay(rayOrigin, rayDir * rayDistance, rayHit.collider ? Color.green : Color.red);

            if (!rayHit.collider)
            {
                Debug.Log("detected");
                float xpos = Mathf.MoveTowards(
                    transform.position.x,
                    player.transform.position.x,
                    huntSpeed * Time.deltaTime);

                lastKnownPosition = player.transform.position;

                transform.position = new Vector3(xpos, transform.position.y, transform.position.z);
                JumpCheck();
            }
            else
            {
                transform.position = new Vector3(lastKnownPosition.x, transform.position.y, transform.position.z);
                JumpCheck();
                huntTime -= Time.deltaTime;
            }


        }

        if (Vector3.Distance(player.transform.position, this.transform.position) <= outerDetectionRadius
            && detectionholdupTime >= 0) return;

        if (Vector3.Distance(player.transform.position, this.transform.position) >= outerDetectionRadius &&
            huntTime >= 0)
        {
            huntTime -= Time.deltaTime;
        }

        if (Vector3.Distance(player.transform.position, this.transform.position) >= outerDetectionRadius ||
            huntTime <= 0)
        {
            Debug.Log("not detected");
            ChangeState(EnemyStates.Idle);
            spotted = false;
            detectionholdupTime = 1.0f;
            huntTime = 2.0f;
        }
        
    }
    


    private void JumpCheck()
    {
        Vector2 rayOrigin = (Vector2)transform.position + new Vector2(direction * raycastOffset, 0.3f);

        RaycastHit2D wallCheck =
            Physics2D.Raycast(rayOrigin, Vector3.right * direction, 2f, LayerMask.GetMask("Ground"));

        Debug.DrawRay(rayOrigin, (Vector3.right * direction) * 2f, wallCheck.collider ? Color.green : Color.red);

        if (wallCheck.collider)
        {
            if (!isJumping)
            {
                enemyBody.AddForce(Vector2.up * 8f, ForceMode2D.Impulse);
                Debug.Log("Jump!!");
                isJumping = true;
                
            }
        }
    }

    private void Idle()
    {
        idleTimer -= Time.deltaTime;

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

        Vector2 rayOrigin = (Vector2)transform.position + new Vector2(direction * raycastOffset, 0.3f);

        RaycastHit2D rayHit = Physics2D.Raycast(rayOrigin, Vector2.down, rayDistance, LayerMask.GetMask("Ground"));

        Debug.DrawRay(rayOrigin, Vector2.down * rayDistance, rayHit.collider ? Color.green : Color.red);

        if (idleToPatroltimer <= 0 || (raycastOffset < 0.1 && raycastOffset > 0))
        {
            if (!rayHit.collider)
            {
                direction *= -1;
                ChangeState(EnemyStates.Idle);
            }
        }

        transform.Translate(Vector2.right * (direction * patrolSpeed * Time.deltaTime));

        if (spotted) ChangeState(EnemyStates.Detect);
    }


    void OnTriggerStay2D(Collider2D other)
    {
        
        RaycastPlayer(other);
    }

    void RaycastPlayer(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Vector2 rayOrigin = new Vector2(test.position.x, test.position.y);

            Vector2 rayDir = (other.transform.position - detectionZone.transform.position).normalized;

            float rayDistance = Vector2.Distance(rayOrigin, other.transform.position);

            RaycastHit2D rayHit = Physics2D.Raycast(rayOrigin, rayDir, rayDistance,
                LayerMask.GetMask("Ground"));

            Debug.DrawRay(rayOrigin, rayDir * rayDistance, rayHit.collider ? Color.green : Color.red);

            if (!rayHit.collider)
            {
                spotted = true;
                ChangeState(EnemyStates.Detect);
            }
            else spotted = false;
        }
    }


    private void ChangeState(EnemyStates nextState)
    {
        currentstate = nextState;

        if (nextState == EnemyStates.Idle)
        {
            idleTimer = 1.5f;
        }
    }


    private void FixedUpdate()
    {
        if (enemyBody.linearVelocityY <= 0.1f)
        {
            isJumping = false;
        }
    }

    // Update is called once per frame
    void Update()
    {

        currenthitbox = runHitBox.isActiveAndEnabled ? runHitBox : idleHitBox;

        // Statecheck of the enemy, easy to add new functions and states
        switch (currentstate)
        {
            case EnemyStates.Idle:
                Idle();
                break;

            case EnemyStates.Patrol:
                Patrol();
                break;

            case EnemyStates.Detect:
                Detect();
                break;
        }
        //TODO: if removed from original platform, try to search for a new underneath w GetComponent and using the Layermask Ground
    }
    
    public enum EnemyStates
    {
        Idle,
        Patrol,
        Detect
    }
}

