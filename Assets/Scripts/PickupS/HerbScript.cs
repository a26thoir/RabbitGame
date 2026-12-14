using UnityEngine;

public class HerbScript : MonoBehaviour
{
    private Animator animator;

    private int herbValue = 1;
    

    public void Collect()
    {
        CoinManager.Coinmanager.Addherbs(herbValue);
    }
}
