using System;
using UnityEngine;

public class PickupScript : MonoBehaviour
{
   private Rigidbody2D rb;


   private void OnTriggerEnter2D(Collider2D other)
   {
      switch (other.tag)
      {
         case "Coin":
            other.GetComponent<Coin>().Collect();
            break;
         case "HerbScript":
            other.GetComponent<HerbScript>().Collect();
            break;
      }
   }
}
