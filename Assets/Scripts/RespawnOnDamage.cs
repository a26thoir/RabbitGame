using System;
using System.Collections.Generic;
using UnityEngine;

public class RespawnOnDamage : MonoBehaviour
{
    private GameObject player;
    [SerializeField] private GameObject pointOverwrite;

    [SerializeField] private Collider2D[] colliders;
    
    public Health health;


    private void Awake()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }

        if (pointOverwrite == null)
        {
            pointOverwrite = GameObject.Find("PointOverwrite");
        }
        
        colliders = GetComponents<Collider2D>();
        if (health == null && player.GetComponentInChildren<Health>() != null)
        {
            health = player.GetComponentInChildren<Health>();
        }
        else if (health == null && player.GetComponentInChildren<Health>() == null)
        {
            player.gameObject.AddComponent<Health>();
        }

        foreach (Collider2D colliderBox in colliders)
        {
            colliderBox.isTrigger = true;
        }
    }
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            health.respawnPoint = pointOverwrite.transform.position;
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
