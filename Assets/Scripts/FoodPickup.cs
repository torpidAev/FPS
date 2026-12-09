using UnityEngine;

public class FoodPickup : MonoBehaviour
{
    public float healValue = 15;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            FindFirstObjectByType<VisionDiminish>().RestoreVision();

            PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.Heal(healValue);
            }

            Destroy(gameObject);
        }
    }
}
