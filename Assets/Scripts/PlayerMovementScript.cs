using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementScript : MonoBehaviour
{
    // Fields

    public bool canMove { get; set; } = true; // Can set movement controls on/ off Reference: Canvas Customizable Script 
    private bool grounded;
    private bool hasBouncedOnWall = false;
    
    private Vector2 inputDirection = Vector2.zero;
    private bool jumpInput = false;
    private bool sprintInput = false;
    private bool hasDashed = false;
    private bool airDashed = false;
    
    private bool jumping = false;
    private bool sprinting = false;
    private Vector2 horizontalVelocity = Vector2.zero; 
    private Vector2 verticalVelocity = Vector2.zero; 
    private float timeSinceMoveInput = 1.0f; 
    private float lastInputX = 0.0f;
    private float timeSinceFalling = 0.0f;
    private Vector3 lastPos = Vector3.zero;

    public bool controlEnabled { get; set; } = true;
    
    [Header("Components")]
    [SerializeField] private Rigidbody2D rigidbody;
    [SerializeField] private Transform transform;
    [SerializeField] private CapsuleCollider2D groundCollider;
    [SerializeField] private CapsuleCollider2D wallCollider;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private LayerMask groundLayer = 6;
    [SerializeField] private Animator animator;
    [SerializeField] private Camera mainCamera;
    
    [Header("Audio Sources")]
    [SerializeField] private AudioSource jumpAudioSource;
    [SerializeField] private AudioSource wallBounceAudioSource;
    [SerializeField] private AudioSource dashAudioSource;
    [SerializeField] private AudioSource footstepAudioSource;
    
    [Header("Movement Values")]
    [SerializeField] private float maxSprintSpeed = 20f;
    [SerializeField] private float maxWalkSpeed = 8f;
    [SerializeField] private float walkAcceleration = 15f;
    [SerializeField] private float initalSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float groundedDeceleration = 0.05f;
    [SerializeField] private float aerialDeceleration = 0.5f;
    [SerializeField] private float dashSpeed = 30f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 0.75f;
    
    //This dictionary should contain all bools that should be reduced with time,
    private Dictionary<string, float> tickReducedFloats = new Dictionary<string, float>()
    {
        {"dashDur",0f},
        {"dashCD",0f},
        //{"stepSoundDebounce",0f}
    };
    
    // Constructor
    
    // Methods
    
    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        transform = GetComponent<Transform>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        
        rigidbody.gravityScale = 0f;
        controlEnabled = true;
    }
    
    void Start()
    {
        
    }


    void Update()
    {
        //Animation
        Vector2 horizAnimationVelocity = inputDirection;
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




        if (grounded)
        {
            animator.SetBool("Airborne",false);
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
            animator.SetBool("Airborne",true);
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
                float verticalClamp = math.pow(math.clamp(verticalVelocity.y * -1f,-jumpForce,jumpForce),1);
                float verticalPercent = (verticalClamp + jumpForce) / (jumpForce * 2);
                animator.Play("Jumping",0,verticalPercent);
            }
        }
        
        animator.SetBool("Running",running);
        
        //mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position,)
    }

    private void FixedUpdate()
    {
        grounded = isGrounded();
        ApplyGravity();

        bool touchingWall = isTouchingWall();

        if (grounded)
        {
            hasBouncedOnWall = false;
            airDashed = false;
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
            horizontalVelocity.x = inputDirection.normalized.x;
        }
        if (math.abs(lastPos.y - transform.position.y) <= 0.1f && !grounded && verticalVelocity.y > 0)
        {
            verticalVelocity.y = 0;
            jumping = false;
        }
        
        if (touchingWall && !hasBouncedOnWall)
        {
            if (horizontalVelocity.magnitude > initalSpeed + walkAcceleration) 
            {
                wallBounceAudioSource.Play();
                
                horizontalVelocity.x *= -0.8f;
            }
            else if (horizontalVelocity.magnitude < initalSpeed / 2.5) 
            {
                //horizontalVelocity.x *= -1f;
            }
            hasBouncedOnWall = true;
        }
        
        //Toggles sprinting and initiates dash
        if (sprintInput && !sprinting && inputDirection.x != 0)
        {
            sprinting = true;
            
            DashFunction();
            
        }
        else if (!sprintInput && sprinting)
        {
            sprinting = false;
        }
        
        //maxSpeed float controlls the maximum speed of the character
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
        
        if (hasBouncedOnWall) // If wall collision has occurred, character is less responsive while airborne. 
        {
            timeSinceMoveInput = 0; 
            horizontalVelocity.x = math.lerp(horizontalVelocity.x, inputDirection.x * maxSprintSpeed, Time.deltaTime);
            lastInputX = horizontalVelocity.x;
        }
        else if (inputDirection.x != 0) // If player moves horizontally, calculates and applies speed
        {
            timeSinceMoveInput = 0;
            if (math.abs(horizontalVelocity.x) < initalSpeed && grounded)
            {
                horizontalVelocity.x = inputDirection.x * initalSpeed;
            }
            horizontalVelocity = Vector2.ClampMagnitude(horizontalVelocity + (walkAcceleration * Time.deltaTime * inputDirection), maxSpeed);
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
            
            horizontalVelocity.x = lastInputX * math.pow(decel,timeSinceMoveInput * 2);

            if (horizontalVelocity.magnitude < initalSpeed / 1.5) 
            {
                horizontalVelocity = Vector2.zero;
            }

            
        }
        
        
        //Where jumping actually happens
        if (jumpInput && grounded)
        {
            verticalVelocity.y = jumpForce;
            jumping = true;
            grounded = false;

            if (sprinting && inputDirection.x != 0)
            {
                horizontalVelocity.x += jumpForce * inputDirection.normalized.x;
            }
            
            jumpAudioSource.Play();
        }
        //Stops jumping if the key is not held. Or player is currently dashing
        else if (jumping && jumpInput == false)
        {
            jumping = false;
        }

        
        
        rigidbody.linearVelocity = new Vector2(horizontalVelocity.x,verticalVelocity.y);

        lastPos = transform.position;
    }

    // Checks collision with ground
    
    private bool isGrounded()
    {
        return groundCollider.IsTouchingLayers(groundLayer);
        /*Vector2 rayOrigin = transform.position;}
        Vector2 rayDir = Vector2.down;

        RaycastHit2D groundRay = Physics2D.Raycast(rayOrigin, rayDir, 1,groundLayer);

        return (groundRay.collider);
        */
    }

    // Checks collision with wall
    
    private bool isTouchingWall()
    {
        return wallCollider.IsTouchingLayers(groundLayer);
    }

    // Calculates and applies gravity

    private void DashFunction()
    {
        if (tickReducedFloats["dashCD"] <= 0 && !hasDashed && !airDashed)
        {
            hasDashed = true;
            tickReducedFloats["dashCD"] = dashCooldown;
            tickReducedFloats["dashDur"] = dashDuration;
            jumping = false;
                
            horizontalVelocity.x +=  inputDirection.normalized.x * dashSpeed;

            if (!grounded)
            {
                airDashed = true;
            }
                
            dashAudioSource.Play();
        }
    }
    
    private void ApplyGravity()
    {
        if (tickReducedFloats["dashDur"] > 0 && verticalVelocity.y < 0)
        {
            verticalVelocity.y = 0;
        }
        else if (grounded && verticalVelocity.y < 0.0f)
        {
            verticalVelocity.y = -1.0f;
            timeSinceFalling = 0;
        }
        else
        {
            timeSinceFalling += Time.deltaTime;
            float deceleration = 5f;
            if (verticalVelocity.y > 0.0f) // If traveling upward
            {
                if (jumping)
                {
                    deceleration = 2f;
                }
                else
                {
                    deceleration = 40f;
                }
                
            }

            verticalVelocity.y = math.clamp(verticalVelocity.y + (Physics2D.gravity.y * deceleration * Time.deltaTime),-25f,50);
            
        }
    }

    public void onFootstep()
    {
        if (grounded)
        {
            footstepAudioSource.pitch = math.abs(horizontalVelocity.x) / 8;
                    
            footstepAudioSource.Play();
        }
    }

    // Player moves with correct button inputs
    
    public void onMove(InputAction.CallbackContext context)
    {
        if (controlEnabled)
        {
            inputDirection = context.ReadValue<Vector2>().normalized;
        }
    }

    // Registers when player is pressing jump button
    
    public void onJump(InputAction.CallbackContext context)
    {
        if (context.started && controlEnabled)
        {
            jumpInput = true;
        }
        else if (context.canceled && controlEnabled)
        {
            jumpInput = false;
        }
    }

    public void onSprint(InputAction.CallbackContext context)
    {
        if (context.started && controlEnabled)
        {
            sprintInput = true;
            hasDashed = false;
        }
        else if (context.canceled && controlEnabled)
        {
            sprintInput = false;
        }
    }
}
