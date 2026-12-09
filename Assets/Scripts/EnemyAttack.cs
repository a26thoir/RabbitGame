using System;
using NUnit.Framework.Constraints;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] Animator animator;

    [SerializeField] private GameObject player;
    
    [SerializeField] EnemyDetection detectionScript;

    [SerializeField] private DetectionZone detectZoneScript;
    
    [SerializeField] Health health;

    [SerializeField] private GameObject hurtParticle;

    [SerializeField] private float attackCooldown = 1.5f;

    //[SerializeField] private GameObject playerDamageZone;

    private float attackCooldownTimer;


    private void Awake()
    {   
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
        else if (GetComponentInChildren<Animator>() == null)
        {
            gameObject.GetComponentInChildren<SpriteRenderer>().gameObject.GetComponent<Animator>();
            animator = GetComponentInChildren<Animator>();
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
            health = player.GetComponentInChildren<Health>();

        if (hurtParticle == null)
        {
            Debug.Log(gameObject.name + " has no hurt particle attached");
        }
    }
    
    void Update()
    {
        attackCooldownTimer -= Time.deltaTime;
        
    }

    public void TryAttackPlayer()
    {
        if (attackCooldownTimer <= 0)
        {
            animator.SetBool("Attack", true);
            attackCooldownTimer = attackCooldown;
        }
    }

    void PlayerOnHit(int damage)
    {
        if (Physics2D.OverlapCircle(transform.position, 1f, 7))
        {
            GameObject hurtParticleGameObject = Instantiate(hurtParticle, player.transform.position, Quaternion.identity);

            ParticleSystem hurtParticleSystem = hurtParticleGameObject.GetComponentInChildren<ParticleSystem>();
        
            hurtParticleSystem.Play();
        
            hurtParticleSystem.GetComponent<AudioSource>().Play();
        
            health.OnDamage(damage);

            Animator playerAnimator = player.GetComponent<Animator>();
        
            playerAnimator.SetTrigger("Hurt");
        
            Destroy(hurtParticleSystem, 10);
        }
    }
}
