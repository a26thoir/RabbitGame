using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
public class PauseMenu : MonoBehaviour
{
    
    [SerializeField] Animator animator;
    [SerializeField] PlayerInput playerInput;
    
    [SerializeField] private List <Button> pauseButtons = new List<Button>();

    private int menyChoice = 0;

    private float lastToggleTime = -1f;
    
    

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

    public void OnNavigate(InputAction.CallbackContext context)
    {
        if (!context.performed || Time.unscaledTime - lastToggleTime < 0.1f) return;
        
            int trymeny = menyChoice;
            Vector2 value = context.ReadValue<Vector2>().normalized;
            if (value.y < 0) trymeny++;
            if (value.y > 0) trymeny--;

            if (trymeny < pauseButtons.Count && trymeny >= 0)
            {
                menyChoice = trymeny;
            }
            pauseButtons[menyChoice].Select();
        
            if (!context.canceled) return;
    }

    public void OnSubmit(InputAction.CallbackContext context)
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

    public void OnResume(InputAction.CallbackContext context)
    {
        if (!context.started || Time.unscaledTime - lastToggleTime < 0.2f) return;
        lastToggleTime = Time.unscaledTime;
        Debug.Log("resume");
        isPaused = false;
        animator.SetTrigger("NotPause");
        playerInput.SwitchCurrentActionMap("Player");
        menyChoice = 0;
    }

    public void Continue()
    {
        if(Time.unscaledTime - lastToggleTime < 0.2f) return;
        lastToggleTime = Time.unscaledTime;
        Debug.Log("resume");
        isPaused = false;
        animator.SetTrigger("NotPause");
        playerInput.SwitchCurrentActionMap("Player");
        menyChoice = 0;
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (!context.started || Time.unscaledTime - lastToggleTime < 0.2f) return;
        
        lastToggleTime = Time.unscaledTime;
        Debug.Log("pause");
        isPaused = true;
        animator.SetTrigger("Pause");
        playerInput.SwitchCurrentActionMap("UI");
        
        menyChoice = 0;
        if (pauseButtons.Count > 0)
        {
            Debug.Log(pauseButtons[0].name);
        }
        
    }

    private void Resume()
    {
        Time.timeScale = 1;
    }


    private void Paused()
    {
        Time.timeScale = 0;
    }
    
}
