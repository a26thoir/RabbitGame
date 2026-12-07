using System;
using NUnit.Framework.Constraints;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] Animator animator;

    [SerializeField] private GameObject player;
    
    [SerializeField] EnemyDetection detectionScript;
    
    [SerializeField] Health health;

    [SerializeField] private GameObject hurtParticle;
    
    [SerializeField] AudioSource hurtSound;

    [SerializeField] private float attackCooldown = 1.5f;

    [SerializeField] private GameObject playerDamageZone;

    private float attackCooldownTimer;


    private void Awake()
    {   
        if (animator == null)
            animator = GetComponent<Animator>();
        else if (GetComponent<Animator>() == null)
        {
            gameObject.AddComponent<Animator>();
            animator = GetComponent<Animator>();
        }
        if (player == null)
            player = GameObject.FindWithTag("Player");
        if (detectionScript == null)
            detectionScript = GetComponent<EnemyDetection>();
        else if (GetComponent<EnemyDetection>() == null)
        {
            gameObject.AddComponent<EnemyDetection>();
            detectionScript = GetComponent<EnemyDetection>();
        }
        if (health == null)
            health = player.GetComponent<Health>();

        if (hurtParticle == null)
        {
            Debug.Log(gameObject.name + " has no hurt particle attached");
        }

        if (hurtSound == null)
        {
            Debug.Log(gameObject.name + " has no hurt sound attached");
        }
    }

    public void TryAttackPlayer()
    {
        if(attackCooldownTimer <= 0) 
            animator.SetTrigger("Attack");
    }

    public void DoAttackPlayer()
    {
        
    }

    void PlayerOnHit(int damage)
    {
        //Insert HurtSFX
        //Insert HurtParticleSpawn
        //Insert HurtAnimation
        health.OnDamage(damage);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        attackCooldownTimer -= Time.deltaTime;
    }
}
