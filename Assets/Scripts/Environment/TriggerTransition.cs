using UnityEngine;

public class TriggerTransition : MonoBehaviour
{
    [SerializeField] RoomTransition roomTransition;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            roomTransition.AnimationTrigger();
        }
    }
}
