using UnityEngine;

public class FoodPickup : MonoBehaviour
{
    [SerializeField] private AudioClip ChompSFX;
    private AudioSource audioSource;
    public float healValue = 15;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

    }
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

            if (ChompSFX != null)
            {
                AudioSource.PlayClipAtPoint(ChompSFX, transform.position);
            }

            Destroy(gameObject);
        }
    }
}
