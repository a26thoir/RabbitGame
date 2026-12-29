using System;
using UnityEngine;

public class HerbScript : MonoBehaviour
{
    private Animator animator;

    [SerializeField] private int herbValue = 1;
    
    private AudioSource collectAudioSource;


    private void Awake()
    {   
        if (animator == null)
            animator = GetComponent<Animator>();
        if (collectAudioSource == null)
            collectAudioSource = GetComponent<AudioSource>();
    }

    public void Collect()
    {
        CoinManager.Coinmanager.Addherbs(herbValue);
        animator.SetTrigger("Collect");
    }

    public void Destroy()
    {
        Destroy(gameObject, 0.5f);
    }
    
    public void CollectSound()
    {
        collectAudioSource.Play();
    }
    
}
