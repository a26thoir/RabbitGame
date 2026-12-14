using System;
using UnityEngine;

public class OutOfBounds : MonoBehaviour
{
    [SerializeField]
    public GameObject player;
    
    [SerializeField]
    private Health health;

    [SerializeField]
    private GameObject blood;


    private void Awake()
    {
        if (player == null)
        {
            player = GameObject.Find("PlayerCharacter");
        }

        if (health == null)
        {
            health = player.GetComponentInChildren<Health>();
        }
    }
    
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameObject bloody = Instantiate(blood, player.transform.position, Quaternion.identity);
            
            ParticleSystem bloodparticle = bloody.GetComponentInChildren<ParticleSystem>();
            
            bloody.gameObject.GetComponent<AudioSource>().Play();
            
            bloodparticle.Play();
            
            Destroy(bloody, 10);
            
            player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            player.GetComponent<Rigidbody2D>().angularVelocity = 0;
            
            health.OutofBounds();
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
