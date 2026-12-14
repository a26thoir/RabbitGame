using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomTransition : MonoBehaviour
{
    [Header("IMPORTANT")]
    [SerializeField] private string targetSceneName;

    [SerializeField] private int targetSceneIndex;

    [Header("Components")]
    [SerializeField] private Collider2D exitCollider;
    
    [SerializeField] private Animator animator;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void Awake()
    {
        exitCollider = GetComponent<Collider2D>();
    }

    public void AnimationTrigger()
    {
        animator.SetTrigger("FadeOut");
    }

    public void NextScene()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextSceneIndex <= SceneManager.sceneCountInBuildSettings)
        {
            if (SceneManager.GetActiveScene().name != targetSceneName && SceneManager.GetActiveScene().buildIndex < nextSceneIndex)
            {
                SceneManager.LoadScene(targetSceneName);
            }
            else if (SceneManager.GetActiveScene().buildIndex != targetSceneIndex)
            {
                SceneManager.LoadScene(nextSceneIndex);
            }  
        }
        
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            animator.SetTrigger("FadeOut");
        }
    }
}
