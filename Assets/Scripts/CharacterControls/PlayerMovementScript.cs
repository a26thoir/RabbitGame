using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovementScript : MonoBehaviour
{
    // Fields

    public bool canMove { get; set; } =
        true; // Can set movement controls on/ off Reference: Canvas Customizable Script 
    
    public bool grounded;
    public bool hasBouncedOnWall = false;

    private Vector2 inputDirection = Vector2.zero;
    public bool jumpInput = false;
    private bool sprintInput = false;
    private bool dashInput = true;
    public bool airDashed = false;
    public bool inAirStream = false;

    public bool jumping = false;
    public bool sprinting = false;
    public Vector2 horizontalVelocity = Vector2.zero;
    public Vector2 verticalVelocity = Vector2.zero;
    private Vector2 currentlyFacing = new(1, 0); // Dictates direction character faces
    private float timeSinceMoveInput = 1.0f;
    private float wallJumpDir = 0f;
    private float lastInputX = 0.0f;
    private float dashDirectionX = 1.0f;
    private float timeSinceGrounded = 0.0f; // Allows for adjusting minimum Jump height
    private bool alreadyJumped = false;
    private int wallJumpsLeft = 3;

    private Vector3 lastPos = Vector3.zero;

    public bool controlEnabled { get; set; } = true;

    [Header("Components")] [SerializeField]
    private Rigidbody2D rigidbody;

    [SerializeField] private Transform transform;
    [SerializeField] private GravityScript gravityScript;
    [SerializeField] private Collider2D collider;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;
    [SerializeField] private Camera mainCamera;

    [Header("Audio Sources")] [SerializeField]
    private AudioSource jumpAudioSource;

    [SerializeField] private AudioSource wallBounceAudioSource;
    [SerializeField] private AudioSource dashAudioSource;
    [SerializeField] private AudioSource footstepAudioSource;
    [SerializeField] private AudioSource groundSplatAudioSource; // Currently Not Used
    [SerializeField] private AudioSource driftAudioSource; // Currently Not Used

    [Header("Movement Values")] [SerializeField]
    private float maxSprintSpeed = 20f;
    public bool canWallJump = false;

    [SerializeField] private float maxWalkSpeed = 8f;
    [SerializeField] private float walkAcceleration = 15f;
    [SerializeField] private float initalSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float wallJumpSpeed = 6f;
    [SerializeField] private float groundedDeceleration = 0.05f;
    [SerializeField] private float aerialDeceleration = 0.5f;
    [SerializeField] private float dashSpeed = 30f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 0.75f;

    //This dictionary should contain all bools that should be reduced with time,
    private Dictionary<string, float> tickReducedFloats = new Dictionary<string, float>()
    {
        { "dashDur", 0f },
        { "dashCD", 0f },
        { "walkPressed", 0f}, // Currently Not Used
        { "jumpPressed", 0f}, // Currently Not Used
        { "movementOverwrite", 0f}
        //{"stepSoundDebounce",0f}
    };

    // Constructor

    // Methods

    private void Awake()
    {
        canWallJump = SceneManager.GetActiveScene().name == "Room2";
        
        rigidbody = GetComponent<Rigidbody2D>();
        collider = GetComponent<Collider2D>();
        transform = GetComponent<Transform>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        gravityScript = GetComponent<GravityScript>();

        rigidbody.gravityScale = 0f;
        controlEnabled = true;
    }

    void Update()
    {
        //Animation
        Vector2 horizAnimationVelocity = inputDirection; // Changed from "currentlyFacing" to "inputDirection"
        if (hasBouncedOnWall)
        {
            horizAnimationVelocity = horizontalVelocity;
        }

        bool running = inputDirection.x != 0;

        if (horizAnimationVelocity.x > 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (horizAnimationVelocity.x < 0)
        {
            spriteRenderer.flipX = false;
        }



        if (tickReducedFloats["dashDur"] > 0)
        {
            animator.Play("Dashing", 0, 0f);
        }
        else if (grounded)
        {
            animator.SetBool("Airborne", false);
            if (running)
            {
                animator.speed = math.abs(horizontalVelocity.x) / 8;
            }
            else
            {
                animator.speed = 1f;
            }
        }
        else
        {
            animator.SetBool("Airborne", true);
            animator.speed = 0f;


            if (sprinting)
            {
                if (verticalVelocity.y > 0)
                {
                    animator.Play("Running", 0, 0.35f);
                }
                else
                {
                    animator.Play("Running", 0, 0.5f);
                }
            }
            else
            {
                float span = 1f;
                float verticalClamp = math.pow(math.clamp(verticalVelocity.y * -0.85f, -jumpForce * span, jumpForce * span), 1);
                float verticalPercent = (verticalClamp + jumpForce) / (jumpForce * span * 2);
                animator.Play("Jumping", 0, verticalPercent);
            }
        }
        
        animator.SetBool("Running", running);
        animator.SetBool("Dashing", tickReducedFloats["dashDur"] > 0);

        //mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position,)
    }

    

    private void FixedUpdate()
    {
        horizontalVelocity.x = rigidbody.linearVelocity.x;
        if (!grounded)
        {
            verticalVelocity.y = rigidbody.linearVelocity.y;
        }
        
        timeSinceGrounded += Time.deltaTime;
        grounded = gravityScript.IsGrounded();
        
        if (grounded)
        {
            wallJumpsLeft = 3;
        }
        
        
        bool touchingWall = canWallJump && gravityScript.isTouchingWall() && !grounded && wallJumpsLeft > 0;

        if (touchingWall || grounded)
        {
            airDashed = false;
        }
        
        verticalVelocity =
            gravityScript.ApplyGravity(grounded, verticalVelocity, jumping, tickReducedFloats["dashDur"] > 0);
        if (touchingWall && !jumping)
        {
            verticalVelocity.y = -5f;
            horizontalVelocity.x = 0f;
        }
        

        

        var floatsList = tickReducedFloats.Keys.ToList();

        //This loop reduces values in tickReducedFloats by Time.deltaTime
        
        for (int i = 0; i < floatsList.Count; i++)
        {
            var keyName = floatsList[i];
            var floatValue = tickReducedFloats[keyName];

            if (floatValue > 0f)
            {
                tickReducedFloats[keyName] -= Time.deltaTime;
            }
            else if (floatValue < 0f)
            {
                tickReducedFloats[keyName] = 0f;
            }
        }

        if (math.abs(lastPos.x - transform.position.x) <= 0.1f && touchingWall && horizontalVelocity.x != 0)
        {
            //horizontalVelocity.x = inputDirection.normalized.x;
        }

        if (math.abs(lastPos.y - transform.position.y) <= 0.1f && !grounded && verticalVelocity.y > 0)
        {
            verticalVelocity.y = 0;
            jumping = false;
        }

        /*if (touchingWall && !hasBouncedOnWall)
        {
            if (Math.Abs(horizontalVelocity.magnitude) >= 15f) // Changed from "> initalSpeed + walkAcceleration" to ">= 15f"
            {
                wallBounceAudioSource.Play();

                horizontalVelocity.x *= -0.8f;
            }
            else if (horizontalVelocity.magnitude < initalSpeed / 2.5)
            {
                //horizontalVelocity.x *= -1f;
            }

            hasBouncedOnWall = true;
        }*/

        //Toggles sprinting and initiates dash
        if (sprintInput && !sprinting)
        {
            sprinting = true;

            

        }
        else if (!sprintInput && sprinting)
        {
            sprinting = false;
        }
        
        DashFunction();
        
        //maxSpeed float controls the maximum speed of the character
        float maxSpeed = maxWalkSpeed;
        if (tickReducedFloats["dashDur"] > 0)
        {
            maxSpeed = dashSpeed;
        }
        
        else if (sprinting)
        {
            if (jumping)
            {
                maxSpeed = jumpForce;
            }
            else
            { 
                maxSpeed = maxSprintSpeed;
            }

        }

        if (tickReducedFloats["dashDur"] > 0 || tickReducedFloats["movementOverwrite"] > 0)
        {
            
        }
        else if (hasBouncedOnWall) // If wall collision has occurred, character is less responsive while airborne. 
        {
            timeSinceMoveInput = 0;
            horizontalVelocity.x = math.lerp(horizontalVelocity.x, inputDirection.x * maxSprintSpeed, Time.deltaTime);
            lastInputX = horizontalVelocity.x;
        }
        
        else if (inputDirection.x != 0 && sprinting) // If player moves horizontally, calculates and applies speed
        {
            timeSinceMoveInput = 0;
            float actualSpeed = walkAcceleration;
            
            if (math.abs(horizontalVelocity.x) < initalSpeed && grounded)
            {
                horizontalVelocity.x = inputDirection.x * initalSpeed;
            }

            if (RabbitDrift()) actualSpeed = walkAcceleration * 4.5f;

            horizontalVelocity =
                Vector2.ClampMagnitude(horizontalVelocity + (actualSpeed * Time.deltaTime * inputDirection), // Changed "walkAcceleration" to "actualSpeed"
                    maxSpeed);
            lastInputX = horizontalVelocity.x;
        }
        
        else if (inputDirection.x != 0)
        {
            //print(inputDirection);
            horizontalVelocity.x = inputDirection.x * maxWalkSpeed;
            timeSinceMoveInput = 0;
            lastInputX = horizontalVelocity.x;
        }
        
        else // If no horizontal player input is detected, velocity/ movement is decelerated
        {
            timeSinceMoveInput += Time.deltaTime;
            sprinting = false;

            float decel = aerialDeceleration;
            if (grounded)
            {
                decel = groundedDeceleration;
            }

            if (grounded && horizontalVelocity.x < initalSpeed)
            {
                decel *= decel;
            }

            horizontalVelocity.x = lastInputX * math.pow(decel, timeSinceMoveInput * 2); 

            if (horizontalVelocity.magnitude < initalSpeed / 1.5)
            {
                horizontalVelocity = Vector2.zero;
            }
            
        }

        bool collisionAllowsJump = grounded || gravityScript.CoyoteTimeActive() || touchingWall;

        //Where jumping actually happens
        if (inAirStream)
        {
            jumping = false;
        }
        else if (jumpInput && collisionAllowsJump)
        {
            if (!alreadyJumped)
            {
                alreadyJumped = true;
                gravityScript.RemoveCoyoteTime();
                verticalVelocity.y = jumpForce;
                jumping = true;
                grounded = false;
                timeSinceGrounded = 0.0f;

                if (touchingWall)
                {
                    horizontalVelocity.x = wallJumpDir * wallJumpSpeed;
                    wallJumpsLeft--;
                    tickReducedFloats["movementOverwrite"] = 0.2f;
                }
            }
            
            // THOR/ Nothing noteable changes when removed?
            //if (sprinting && inputDirection.x != 0) 
            //{
            // horizontalVelocity.x += jumpForce * inputDirection.normalized.x; 
            // }
        }
        //Stops jumping if the key is not held. Or player is currently dashing
        else if (jumping && jumpInput == false && timeSinceGrounded >= 0.15f)
        {
            jumping = false;
        }

        
        
        rigidbody.linearVelocity = new Vector2(horizontalVelocity.x, verticalVelocity.y);

        lastPos = transform.position;
    }
    
    private void OnCollisionEnter2D(Collision2D other)
    {
        float xDelta = collider.bounds.center.x - other.GetContact(0).point.x;

        tickReducedFloats["movementOverwrite"] = 0f;
        
        if (xDelta > 0)
        {
            wallJumpDir = 1f;
        }
        else
        {
            wallJumpDir = -1f;
        }
    }


    private void DashFunction()
    {
        if (tickReducedFloats["dashCD"] <= 0 && !dashInput && !airDashed)
        {
            dashInput = true;
            tickReducedFloats["dashCD"] = dashCooldown;
            tickReducedFloats["dashDur"] = dashDuration;
            jumping = false;

            horizontalVelocity.x += dashDirectionX * dashSpeed;

            if (!grounded)
            {
                airDashed = true;
            }
            dashAudioSource.Play();
            Debug.Log("Dash");
        }
    }

    
    // For audio 
    public void OnJumpAnimation()
    {
        if (!jumpAudioSource.isPlaying)
        {
            jumpAudioSource.Play();
        }
    }

    
    // For audio 
    /*public void OnDash()
    {
        if (!dashAudioSource.isPlaying)
        {
            Debug.Log("Dash");
        }
    }*/
    
    // For audio

    public void OnFootstep()
    {
        if (grounded)
        {
            footstepAudioSource.pitch = math.abs(horizontalVelocity.x) / 8;

            footstepAudioSource.Play();
        }
    }
    
    // For audio, currently Not Used
    
    // public void OnDrift()
    // {
    // if (!driftAudioSource.isPlaying) driftAudioSource.isPlaying;
    // }

    // Checks if player is trying to move Sylwia in the direction opposite of what she's facing, whilst grounded
    public bool RabbitDrift()
    {
        // if the directions are conflicting, the distribution will always be one negative and one positive value,
        // thus a multiplication of the two will always result in a negative; sub zero = RabbitDrift
        if (grounded && rigidbody.linearVelocity.x * currentlyFacing.x < 0)  
        {
            return true;
        }
        return false;
    }

    // Triggers when player is tapping the movement buttons
    
    public void OnTurn(InputAction.CallbackContext context)
    {
        if (context.started && controlEnabled)
        {
            currentlyFacing = context.ReadValue<Vector2>().normalized;
        }
    }
    
    // Player moves with correct button inputs

public void OnMove(InputAction.CallbackContext context)
    {
        if (controlEnabled)
        {
            inputDirection = context.ReadValue<Vector2>().normalized;
            currentlyFacing = inputDirection;
            if (inputDirection.x > 0)
            {
                dashDirectionX = 1;
            }
            else if (inputDirection.x < 0)
            {
                dashDirectionX = -1;
            }
        }
        else
        {
            inputDirection = Vector2.zero;
        }
    }

    // Registers when player is pressing jump button
    
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started && controlEnabled)
        {
            jumpInput = true;
            alreadyJumped = false;
        }
        else if (context.canceled && controlEnabled)
        {
            jumpInput = false;
        }
    }

    // Registers when player is pressing dash/ sprint button
    
    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.started && controlEnabled)
        {
            sprintInput = true;
            dashInput = false;
        }
        else if (context.canceled && controlEnabled)
        {
            sprintInput = false;
        }
    }
    
}
