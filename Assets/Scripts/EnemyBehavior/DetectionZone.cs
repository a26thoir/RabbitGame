using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class DetectionZone : MonoBehaviour
{
  [FormerlySerializedAs("col")] public List<Collider2D> collidersDetected = new List<Collider2D>();

  private void Awake()
  {
  }


  private void OnTriggerEnter2D(Collider2D other)
  {
    if (other.CompareTag("Player"))
    {
      collidersDetected.Add(other);
    }
    
  }

  private void OnTriggerExit2D(Collider2D other)
  {
    if (other.CompareTag("Player"))
    {
      collidersDetected.Remove(other);

    }
  }
}
