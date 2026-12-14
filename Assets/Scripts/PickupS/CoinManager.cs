using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Coinmanager;

    public int coinCount = 0;

    public int herbCount = 0;

    void Awake()
    {
        if (Coinmanager == null)
        {
            Coinmanager = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Addcoins(int amount)
    {
        coinCount += amount;
    }
    
    public void Addherbs(int amount)
    {
        herbCount += amount;
    }

}
