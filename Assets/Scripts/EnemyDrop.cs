using UnityEngine;

public class EnemyDrop : MonoBehaviour
{
    public GameObject itemPrefab;
    public float dropChance = 50f;
    public float spawnHeight = 1f;
    
    public void DropLoot()
    {
        TryDropLoot();
    }

    private void TryDropLoot()
    {
        if (itemPrefab == null) return;

        if (Random.Range(0f, 100f)<= dropChance)
        {
            Instantiate (itemPrefab, transform.position, Quaternion.identity);
        }
    }

}
