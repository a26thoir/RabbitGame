using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections.Generic;

public class PauseMenu : MonoBehaviour
{
    
    [SerializeField] Animator animator;
    [SerializeField] PlayerInput playerInput;
    
    [SerializeField] private List <Button> pauseButtons = new List<Button>();

    private int menyChoice = 0;
    
    

    private bool isPaused;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isPaused)
        {
            Paused();
        }
        else 
        {
            Resume();
        }
    }

    private void OnNavigate(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            return;
        }

        if (context.performed)
        {
            int trymeny = menyChoice;
            Vector2 value = context.ReadValue<Vector2>().normalized;
            if (value.y < 0) trymeny--;
            if (value.y > 0) trymeny++;

            if (trymeny < pauseButtons.Count || trymeny >= 0)
            {
                menyChoice = trymeny;
            }
        }
    }

    private void OnSubmit(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            return;
        }

        if (context.performed)
        {
            pauseButtons[menyChoice].onClick.Invoke();
        }
    }

    public void Pause()
    {
            isPaused = !isPaused;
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
        
        animator.SetBool("isPaused", isPaused);
        
        playerInput.SwitchCurrentActionMap("Player");
        
        Time.timeScale = 1;
    }


    private void Paused()
    {
        isPaused = true;
     
        animator.SetBool("isPaused", isPaused);
        
        playerInput.SwitchCurrentActionMap("UI");
        
        Time.timeScale = 0;
    }
}
