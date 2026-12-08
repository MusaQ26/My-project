
using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int damage = 10;
    public float damageCooldown = 1f;

    private float nextDamageTime = 0f;

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (Time.time >= nextDamageTime)
            {
                GameManager.instance.TakeDamage(damage);

                nextDamageTime = Time.time + damageCooldown;
            }
        }
    }
}
