using System;
using Unity.VisualScripting;
using UnityEngine;

public class MushroomBounceScript : MonoBehaviour
{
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
        BoxCollider2D triggerCollider = GetComponent<BoxCollider2D>();

        triggerCollider.isTrigger = true;

        Vector2 colliderSize = triggerCollider.size;
        colliderSize.y = 1.25f;
        triggerCollider.size = colliderSize;

    }

    private void ActivateJumpBoost(Collider2D other)
    {
        Debug.Log("huhs");
        if (other.gameObject.CompareTag("Player"))
        {
            
            PlayerMovementScript plrMoveScript = other.gameObject.GetComponent<PlayerMovementScript>();

            if (plrMoveScript.jumpInput)
            {
                print("bro?");
                plrMoveScript.verticalVelocity.y = 25;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        ActivateJumpBoost(other);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        ActivateJumpBoost(other);
    }
}
