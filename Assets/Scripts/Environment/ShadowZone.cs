using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ShadowZone : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    [Header("Components")]
    [SerializeField] private Collider2D collider;
    [SerializeField] private Renderer renderer;
    [SerializeField] private Tilemap tilemap;

    [Header("Values")]
    [SerializeField] private float inAlpha = 0.0f;
    [SerializeField] private float outAlpha = 1.0f;
    
    private Color tileColor;
    
    void Start()
    {
        
    }

    private void Awake()
    {
        collider = GetComponent<Collider2D>();
        renderer = GetComponent<Renderer>();
        tilemap = GetComponent<Tilemap>();

        tileColor = tilemap.color;

        tileColor.a = outAlpha;

        collider.isTrigger = true;
    }

    // Update is called once per frame
    void Update()
    {
        Color actualColor = tilemap.color;

        actualColor.a = math.lerp(actualColor.a, tileColor.a, Time.deltaTime);
        
        tilemap.color = actualColor;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            tileColor.a = inAlpha;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            tileColor.a = outAlpha;
        }
    }
}
