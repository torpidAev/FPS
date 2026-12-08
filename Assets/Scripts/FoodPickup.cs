using UnityEngine;

public class FoodPickup : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            FindFirstObjectByType<VisionDiminish>().RestoreVision();

            Destroy(gameObject);
        }
    }
}
