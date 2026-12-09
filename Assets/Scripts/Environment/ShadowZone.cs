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
    [SerializeField] private float fadeTime = 0.5f;
    
    private Color tileColor;
    private float changeTime = 1f;
    private float lerpGoal;
    private float lerpProgress;
    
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

        lerpGoal = outAlpha;
        lerpProgress = lerpGoal;
    }

    // Update is called once per frame
    void Update()
    {
        changeTime = math.clamp(changeTime + (Time.deltaTime / fadeTime), 0f, 1f);
        
        Color actualColor = tilemap.color;

        actualColor.a = math.lerp(lerpProgress, lerpGoal, changeTime);
        
        tilemap.color = actualColor;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            lerpGoal = inAlpha;
            lerpProgress = outAlpha;
            changeTime = 0f;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            lerpGoal = outAlpha;
            lerpProgress = inAlpha;
            changeTime = 0f;
        }
    }
}
