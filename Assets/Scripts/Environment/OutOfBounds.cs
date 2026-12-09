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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player is going to respawn");
            GameObject bloody = Instantiate(blood, player.transform.position, Quaternion.identity);
            
            ParticleSystem bloodparticle = bloody.GetComponentInChildren<ParticleSystem>();
            
            Debug.Log(bloody.transform.position);
            Debug.Log(player.transform.position);
            
            bloody.gameObject.GetComponent<AudioSource>().Play();
            
            bloodparticle.Play();
            
            Destroy(bloody, 10);
            
            health.OutofBounds();
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
