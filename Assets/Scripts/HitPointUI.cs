using System;
using UnityEngine;

public class HitPointUI : MonoBehaviour
{
    [SerializeField] private Health healthScript;

    private int maxHP;
    private int currentHP;

    private void Awake()
    {
        maxHP = healthScript.maxHealth;
        currentHP = healthScript.health;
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
