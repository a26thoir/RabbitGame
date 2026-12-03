using System;
using UnityEngine;

public class RespawnOnDamage : MonoBehaviour
{
    private GameObject player;
    
    private Collider2D respawnHitbox;
    
    public Health health;


    private void Awake()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }
        
        if (respawnHitbox == null && GetComponent<Collider2D>() != null)
        {
            respawnHitbox = GetComponent<Collider2D>();
        }
        else if (respawnHitbox == null && GetComponent<Collider2D>() == null)
        {
            gameObject.AddComponent<BoxCollider2D>();
        }
        if (health == null && player.GetComponentInChildren<Health>() != null)
        {
            health = player.GetComponentInChildren<Health>();
        }
        else if (health == null && player.GetComponentInChildren<Health>() == null)
        {
            player.gameObject.AddComponent<Health>();
        }
    }


    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            health.respawnPoint = respawnHitbox.transform.position;
            Debug.Log("this is a new respawn point" + health.respawnPoint);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
