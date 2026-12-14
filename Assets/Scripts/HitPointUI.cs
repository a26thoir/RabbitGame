using System;
using UnityEngine;
using UnityEngine.UI;

public class HitPointUI : MonoBehaviour
{
    [SerializeField] private Health healthScript;
    
    [Header("Sprite Assets")]
    [SerializeField] private Sprite emptyHeart;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Image[] hearts;
    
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
        currentHP = healthScript.health;
        for (int i = 0; i < hearts.Length; i++)
        {
            Image currentHeart = hearts[i];
            
            if (i < currentHP)
            {
                currentHeart.sprite = fullHeart;
            }
            else
            {
                if (emptyHeart)
                {
                    currentHeart.sprite = emptyHeart;
                }
                else
                {
                    currentHeart.sprite = fullHeart;
                    currentHeart.color = Color.black;
                }
            }
        }
    }
}
