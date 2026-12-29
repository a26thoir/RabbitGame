using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Random = System.Random;

public class GodRayScript : MonoBehaviour
{
    [SerializeField] private Light2D light;

    private Random randomizar = new Random();

    private float baseLength;
    private Vector3 baseScale;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void Awake()
    {
        light = GetComponent<Light2D>();
        baseLength = transform.localScale.y;
        baseScale = transform.localScale;

        Vector3 newPos = transform.position;
        newPos.z += randomizar.Next(-3, 3);
        transform.position = newPos;
    }

    // Update is called once per frame
    void Update()
    {
        int randInt = randomizar.Next(Convert.ToInt32((transform.localScale.x * 10f) + 20f));
        float intensity = (float)randInt / 30f;
        
        light.intensity = math.lerp(light.intensity,intensity,Time.deltaTime * 5);
        Vector3 newScale = new Vector3(baseScale.x, (baseScale.y * 0.5f) + (intensity * (baseScale.y * 0.5f)), baseScale.z);
        //transform.localScale = Vector3.Lerp(transform.localScale,newScale,Time.deltaTime * 10);
    }
}
