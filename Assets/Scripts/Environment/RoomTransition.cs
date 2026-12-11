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
        DontDestroyOnLoad(gameObject);
        DontDestroyOnLoad(gameObject);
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
        if (SceneManager.GetActiveScene().name != targetSceneName)
        {
            SceneManager.LoadScene(targetSceneName);
        }
        else
        {
            int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextSceneIndex <= SceneManager.sceneCountInBuildSettings)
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
