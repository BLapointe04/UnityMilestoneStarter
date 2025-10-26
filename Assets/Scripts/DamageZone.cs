using UnityEngine;

public class DamageZone : MonoBehaviour
{
    public int damagePerHit = 10;

    private void OnTriggerEnter(Collider other)
    {
        var pc = other.GetComponent<PlayerController>();
        if (pc != null)
        {
            pc.TakeDamage(damagePerHit);
        }
    }
}
