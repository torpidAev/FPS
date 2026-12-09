
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyCounter : MonoBehaviour
{
    public static EnemyCounter Instance;
    public static bool Won = false;

    private void Awake()
    {
        Instance = this;
        Won = false;
    }

    public void BossDefeated()
    {
        if (Won) return;

        Won = true;

        EnemyHealth[] enemies = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);

        foreach (EnemyHealth enemy in enemies)
        {
            Destroy(enemy.gameObject);
        }

        SceneManager.LoadScene("Victory");
    }
}
