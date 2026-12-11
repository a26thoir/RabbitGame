using UnityEngine;
using UnityEngine.InputSystem;

public class followmouse : MonoBehaviour
{

    public float depth = 10f; // distance from camera along Z-axis
    
        void LateUpdate()
        {
            FollowMousePosition();
        }
    
        void FollowMousePosition()
        {
            // Get mouse position in screen space
            
            Vector3 mousePos = Mouse.current.position.ReadValue();
    
            // Set Z depth so it lies in the scene
            mousePos.z = depth;
    
            // Convert screen coordinates to world coordinates
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
    
            // Move the light to that position
            transform.position = worldPos;
            Debug.Log(worldPos);
        }
}
