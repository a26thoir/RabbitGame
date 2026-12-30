using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{

    [SerializeField] public int maxHealth = 3;
    [SerializeField] public int health = 3;
    
    public Vector3 respawnPoint;

    private SpriteRenderer sr;
    
    private Rigidbody2D rb;

    private float time = 1f;
    private float intervall = 0.2f;
    
    [SerializeField] private float invFrameDuration = 0.5f;
    private float invFrame;
    [SerializeField] private PlayerMovementScript movementScript;


    IEnumerator NullMovement(bool isEnemy)
    {
        if (isEnemy) yield break;
        movementScript.controlEnabled = false;
        movementScript.horizontalVelocity = Vector2.zero;
        movementScript.verticalVelocity = Vector2.zero;
        rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
        
        yield return new WaitForSeconds(time);
        movementScript.controlEnabled = true;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    IEnumerator SpriteFlicker()
    {
        
        for (float i = 0f; i <= time; i += intervall)
        {
            sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(intervall);
        }

        sr.enabled = true;
    }

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        
        movementScript = GetComponent<PlayerMovementScript>();
        
        respawnPoint = transform.position;
        
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnDamage(int amount, bool isEnemy)
    {
        if (invFrame <= 0)
        {
            health -= amount;
            invFrame = invFrameDuration;
            
            StartCoroutine(NullMovement(isEnemy));
            StartCoroutine(SpriteFlicker());
            
            if (health > 0) return;
            health = 0;
            Scene scene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(scene.name);
        }
    }

    public void OutofBounds()
    {
            OnDamage(1, false);
            
            transform.position = respawnPoint;
            
    }


    public void AddHealth(int amount)
    {
        health += amount;
    }

    // Update is called once per frame
    void Update()
    {
        invFrame -= Time.deltaTime;
    }
}