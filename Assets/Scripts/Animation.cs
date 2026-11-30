using UnityEngine;
using UnityEngine.InputSystem;


public class NewInputSystem : MonoBehaviour
{
    Animator animator;


    void Start()
    {
        animator = GetComponent<Animator>();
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