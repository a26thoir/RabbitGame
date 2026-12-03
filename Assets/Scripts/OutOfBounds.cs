using System;
using UnityEngine;

public class OutOfBounds : MonoBehaviour
{
    [SerializeField]
    public GameObject player;
    
    [SerializeField]
    private Health health;


    private void Awake()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }

        if (health == null)
        {
            health = player.GetComponentInChildren<Health>();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player is going to respawn");
            health.OnDamage();
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
