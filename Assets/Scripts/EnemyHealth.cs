using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] float hitPoints = 100f;
    [SerializeField] private GameObject deathEffectPrefab;
    [SerializeField] private float deathEffectDuration = 1f;

    bool isDead = false;
    Collider enemyColl;
    EnemyDrop enemyDrop;



    public void  TakeDamage(float damageAmount)
    {
        hitPoints -= damageAmount;
    }

    void Awake()
    {
        enemyColl = GetComponent<Collider>();
        enemyDrop = GetComponent<EnemyDrop>();
    }

    public bool IsDead()
    {
        return isDead;
    }

    private void Update()
    {
        if (hitPoints <= 0 && !isDead)
        {
            isDead = true;
            enemyColl.enabled = false;
            SpawnDeathEffect();
            if (enemyDrop != null)
            {
                enemyDrop.DropLoot();
            }
            Destroy(gameObject);
        }
    }
    private void SpawnDeathEffect()
    {
        if (deathEffectPrefab != null)
        {
            GameObject deathEffect = Instantiate(
                deathEffectPrefab,
                transform.position,
                Quaternion.identity
            );
            Destroy(deathEffect, deathEffectDuration);
        }
    }
}