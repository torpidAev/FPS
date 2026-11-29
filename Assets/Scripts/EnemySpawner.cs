
using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject breadImpPrefab;
    [SerializeField] private GameObject roboMonsterPrefab;
    [SerializeField] private float breadImpInterval = 3f;
    [SerializeField] private float roboMonsterInterval = 8f;
    [SerializeField] private float spawnRadius = 5f;

    void Start()
    {
        StartCoroutine(SpawnEnemy(breadImpInterval, breadImpPrefab));
        StartCoroutine(SpawnEnemy(roboMonsterInterval, roboMonsterPrefab));
    }

    private IEnumerator SpawnEnemy(float interval, GameObject enemy)
    {
        while (true)
        {
            yield return new WaitForSeconds(interval);

            if (enemy == null)
                continue;

            Vector2 randomDirection = Random.insideUnitCircle.normalized;

            Vector3 spawnPosition = transform.position +
                new Vector3(randomDirection.x, 0f, randomDirection.y) * spawnRadius;

            Instantiate(enemy, spawnPosition, Quaternion.identity);
        }
    }
}
