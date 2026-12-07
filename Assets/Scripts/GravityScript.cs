using System;
using UnityEngine;
using Unity.Mathematics;

public class GravityScript : MonoBehaviour
{
    private float timeSinceFalling = 0.0f;
    
    [Header("Fields")]
    [SerializeField] private LayerMask groundLayer = 6;
    [SerializeField] private float hipHeight = 2.0f;
    [SerializeField] private float characterWidth = 2.5f;
    
    [Header("Components")]
    [SerializeField] Collider2D characterCollider;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void Awake()
    {
        characterCollider = GetComponent<Collider2D>();
    }

    // Checks collision with ground
    public bool isGrounded()
    {
        Vector2 rayOrigin = transform.position;
        Vector2 rayDir = Vector2.down;
        
        float relevantHipHeight = hipHeight;
        if (hipHeight < 0)
        {
            relevantHipHeight = characterCollider.bounds.extents.y / 2f;
            //TODO Thor här försöker jag (men misslyckas) att göra hip height beroende av collidern.
        }

        RaycastHit2D groundRay = Physics2D.Raycast(rayOrigin, rayDir, relevantHipHeight,groundLayer);

        return (groundRay.collider);
        
    }

    // Checks collision with wall
    
    public bool isTouchingWall()
    {
        Vector2 rayOrigin = transform.position;

        RaycastHit2D rightRay = Physics2D.Raycast(rayOrigin, Vector2.right, 1,groundLayer);
        RaycastHit2D leftRay = Physics2D.Raycast(rayOrigin, Vector2.left, 1,groundLayer);

        return (rightRay.collider || leftRay.collider);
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
