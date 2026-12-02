using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public float damageValue = 50f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damageValue);
            }
        }
    }
}