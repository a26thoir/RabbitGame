using System;
using UnityEngine;

public class initialdetect : MonoBehaviour
{

    [SerializeField] private EnemyDetection detect;


    private void OnTriggerStay2D(Collider2D other)
    {
        detect.RaycastPlayer(other);
    }
}
