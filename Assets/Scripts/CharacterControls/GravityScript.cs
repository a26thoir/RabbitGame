using System;
using UnityEngine;
using Unity.Mathematics;
using Unity.VisualScripting;

public class GravityScript : MonoBehaviour
{
    private float timeSinceFalling = 0.0f;
    private float coyoteTime = 0.0f;

    [Header("Fields")]
    [SerializeField] private ContactFilter2D groundContactFilter = new ContactFilter2D();
    [SerializeField] private ContactFilter2D wallContactFilter = new ContactFilter2D();
    [SerializeField] private float coyoteTimeDuration = 0f;

    [Header("Components")] 
    [SerializeField] Collider2D characterCollider;

    //Awake is called before start
    
    private void Awake()
    {
        //characterCollider = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Checks collision with ground
    public bool IsGrounded()
    {
        return (characterCollider.IsTouching(groundContactFilter));
    }

    private void FixedUpdate()
    {
        if (IsGrounded())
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
        return (false); //(characterCollider.IsTouching(wallContactFilter));
    }
    
    // Calculates and applies gravity
    
    public Vector2 ApplyGravity(bool grounded,Vector2 verticalVelocity,bool jumping,bool noFall)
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
