using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{

    [SerializeField] public int maxHealth = 3;
    [SerializeField] public int health = 3;
    
    public Vector3 respawnPoint;

    [SerializeField] private float invFrame = 0.5f;
    [SerializeField] private PlayerMovementScript movementScript;

    void Awake()
    {
        {
            respawnPoint = transform.position;
            
            //health = maxHealth;
        }
    }

    public void OnDamage(int amount)
    {
        if (invFrame <= 0)
        {
            health -= amount;
            invFrame = 0.5f;

            if (movementScript)
            {
                movementScript.horizontalVelocity = Vector2.zero;
                movementScript.verticalVelocity = Vector2.zero;
            }
        }
    }

    public void OutofBounds()
    {
        if (invFrame <= 0)
        {
            health--;
            invFrame = 0.5f;
            
            transform.position = respawnPoint;
        }
    }


    public void AddHealth(int amount)
    {
        health += amount;
    }
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        invFrame -= Time.deltaTime;
        
        if (health <= 0)
        {
            health = 0;
            Scene scene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(scene.name);
        }
    }
}