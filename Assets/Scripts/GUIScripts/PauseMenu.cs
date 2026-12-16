using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    
    [SerializeField] Animator animator;
    [SerializeField] PlayerInput playerInput;
    
    

    private bool isPaused;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        
        
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            return;
        }
        
        if (context.performed)
        {
            isPaused = !isPaused;
        }
    }

    private void Resume()
    {
        isPaused = false;
        
        playerInput.SwitchCurrentActionMap("Pause");
        
        Time.timeScale = 1;
    }


    private void Paused()
    {
        isPaused = true;
     
        
        Time.timeScale = 0;
        
    }
}
