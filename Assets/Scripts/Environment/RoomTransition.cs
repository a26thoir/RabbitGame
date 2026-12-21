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

    public void AnimationtoQuit()
    {
        animator.SetTrigger("Quit");
    }

    public void AnimationtoMain()
    {
        animator.SetTrigger("Main");
    }

    public void NextScene(string nextSceneName)
    {
        if (targetSceneName != null)
        {
            nextSceneName = targetSceneName;
        }
        
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            if (SceneManager.GetActiveScene().name != nextSceneName && SceneManager.GetActiveScene().buildIndex < nextSceneIndex)
            {
                Time.timeScale = 1;
                SceneManager.LoadScene(nextSceneName);
            }
            else if (SceneManager.GetActiveScene().buildIndex != targetSceneIndex)
            {
                Time.timeScale = 1;
                SceneManager.LoadScene(nextSceneIndex);
            }  
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            AnimationTrigger();
        }
    }
}
