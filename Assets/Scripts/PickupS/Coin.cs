using UnityEngine;

public class Coin : MonoBehaviour
{
    private Animator anim;

    private int coinValue = 1;

    public void Collect()
    {
        CoinManager.Coinmanager.Addcoins(coinValue);
        Destroy(gameObject);
    }
}
