using UnityEngine;
using UnityEngine.InputSystem;


public class NewInputSystem : MonoBehaviour
{
    private Animator animator;
    private AudioSource audio;


    void Start()
    {
        animator = GetComponent<Animator>();
        audio = GetComponent<AudioSource>();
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
        
        if animator.GetBool("run", true);
        {
            audio.PlayOneShot();
        }
    }
}