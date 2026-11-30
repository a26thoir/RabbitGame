using UnityEngine;
using UnityEngine.InputSystem;

public class NewInputSystem : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] private AudioSource audio;
    
    private bool running = false;


    void Start()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
        if (audio == null)
        {
            audio = GetComponent<AudioSource>();
        }
    }

    void Footsteps()
    {
            audio.Play();
    }

    void Update()
    {
        
        animator.SetBool("run", false);

        if (Keyboard.current[Key.D].IsPressed())
        {
            Debug.Log("D Is Pressed");
            animator.SetBool("run", true);
        }
        if (Keyboard.current[Key.A].IsPressed())
        {
            Debug.Log("A Is Pressed");
            animator.SetBool("run", true);
        }
        
    }
}