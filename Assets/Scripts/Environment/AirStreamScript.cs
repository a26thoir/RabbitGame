using System;
using UnityEngine;

public class AirStreamScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PlayerMovementScript plrMoveScript = other.gameObject.GetComponent<PlayerMovementScript>();

            plrMoveScript.airDashed = false;
            plrMoveScript.jumping = false;
            plrMoveScript.sprinting = false;

            plrMoveScript.inAirStream = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PlayerMovementScript plrMoveScript = other.gameObject.GetComponent<PlayerMovementScript>();

            plrMoveScript.inAirStream = false;
        }
    }
}
