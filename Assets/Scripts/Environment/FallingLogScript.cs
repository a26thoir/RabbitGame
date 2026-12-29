using System;
using UnityEditor.UI;
using UnityEngine;

public class FallingLogScript : MonoBehaviour
{
    [SerializeField] private float transitionTime = 0.5f;
    
    private bool hasFallen = false;
    private bool complete = false;
    private float fallTick = 0f;
    
    private GameObject woodenLog;
    private GameObject goalLog;

    private Vector3 startPos;
    private Vector3 endPos;

    private Quaternion startRot;
    private Quaternion endRot;

    private Vector3 startScale;
    private Vector3 endScale;
    
    private void Awake()
    {
        woodenLog = gameObject.transform.Find("Log").gameObject;
        goalLog = gameObject.transform.Find("LogGoal").gameObject;

        startPos = woodenLog.transform.position;
        endPos = goalLog.transform.position;

        startRot = woodenLog.transform.rotation;
        endRot = goalLog.transform.rotation;

        startScale = woodenLog.transform.localScale;
        endScale = goalLog.transform.localScale;
        
        goalLog.SetActive(false);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (hasFallen && !complete)
        {
            if (Time.time - fallTick >= transitionTime)
            {
                complete = true;
                woodenLog.transform.position = endPos;
                woodenLog.transform.rotation = endRot;
            }
            else
            {
                float lerpAlpha = (Time.time - fallTick) / transitionTime;
                print(lerpAlpha);
                woodenLog.transform.position = Vector3.Lerp(startPos, endPos,lerpAlpha);
                woodenLog.transform.rotation = Quaternion.Lerp(startRot,endRot,lerpAlpha);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!hasFallen && other.gameObject.CompareTag("Player"))
        {
            hasFallen = true;

            fallTick = Time.time;
        }
    }
}
