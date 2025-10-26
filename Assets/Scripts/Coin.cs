using UnityEngine;

public class Coin : MonoBehaviour
{
    public int amount = 1;

    private void OnTriggerEnter(Collider other)
    {
        var pc = other.GetComponent<PlayerController>();
        if (pc != null)
        {
            pc.AddCoin(amount);
            Destroy(gameObject);
        }
    }
}
