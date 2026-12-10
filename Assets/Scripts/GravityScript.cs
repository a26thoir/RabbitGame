using System;
using UnityEngine;
using Unity.Mathematics;
using Unity.VisualScripting;

public class GravityScript : MonoBehaviour
{
    private float timeSinceFalling = 0.0f;
    private float coyoteTime = 0.0f;

    [Header("Fields")] [SerializeField] private LayerMask groundLayer = 6;
    [SerializeField] private float hipHeight = 2.0f;
    [SerializeField] private float characterWidth = 2.5f;
    [SerializeField] private float coyoteTimeDuration = 0f;

    [Header("Components")] 
    [SerializeField] Collider2D characterCollider;

    //Awake is called before start
    
    private void Awake()
    {
        //characterCollider = GetComponent<Collider2D>();
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Checks collision with ground
    public bool isGrounded()
    {
        
        Vector2 rayOrigin = characterCollider.transform.position;
        Vector2 rayDir = Vector2.down;
        
        float relevantHipHeight = hipHeight;
        if (hipHeight < 0)
        {
            relevantHipHeight = characterCollider.bounds.extents.y + 0.1f;
            rayOrigin = characterCollider.bounds.center;
        }

        RaycastHit2D groundRay = Physics2D.Raycast(rayOrigin, rayDir, relevantHipHeight,groundLayer);
        Debug.DrawRay(rayOrigin, rayDir * relevantHipHeight, groundRay.collider ? Color.green : Color.red);
        
        return (groundRay.collider);
        
    }

    private void FixedUpdate()
    {
        if (isGrounded())
        {
            coyoteTime = coyoteTimeDuration;
        }
        else if (coyoteTime > 0)
        {
            coyoteTime -= Time.deltaTime;
        }
    }

    public bool CoyoteTimeActive()
    {
        return (coyoteTime > 0);
    }

    public void RemoveCoyoteTime()
    {
        coyoteTime = 0f;
    }

    // Checks collision with wall
    
    public bool isTouchingWall()
    {
        Vector2 rayOrigin = transform.position;

        RaycastHit2D rightRay = Physics2D.Raycast(rayOrigin, Vector2.right, 1,groundLayer);
        RaycastHit2D leftRay = Physics2D.Raycast(rayOrigin, Vector2.left, 1,groundLayer);

        return (rightRay.collider || leftRay.collider);

        //return (false);
    }
    
    // Calculates and applies gravity
    
    public Vector2 ApplyGravity(bool grounded,Vector2 verticalVelocity,bool jumping,bool noFall, bool isAI)
    {
        if (noFall && verticalVelocity.y < 0)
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
                else if (isAI)
                {
                    deceleration = 40f;
                }
                else
                {
                    deceleration = 40f;
                }
                
            }

            verticalVelocity.y = math.clamp(verticalVelocity.y + (Physics2D.gravity.y * deceleration * Time.deltaTime),-25f,50);
            
        }
        
        return verticalVelocity;
    }
}
