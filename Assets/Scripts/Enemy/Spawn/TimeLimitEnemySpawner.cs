using UnityEngine;

public class TimeLimitEnemySpawner : MonoBehaviour
{
    [Header("“G¶¬ƒVƒXƒeƒ€")]
    [SerializeField] private EnemySpawner enemySpawner;

    [Header("ŠÔØ‚êŒ^‚Ì“G")]
    [SerializeField] private GameObject timeLimitEnemyPrefab;

    // “ñd¶¬–h~
    private bool hasSpawned;
    public bool HasSpawned => hasSpawned;

    // §ŒÀŠÔI—¹‚ÉŠO•”‚©‚çŒÄ‚Ño‚·
    public void OnTimeLimitReached()
    {
        if (hasSpawned)
            return;

        if (enemySpawner == null)
        {
            Debug.LogError("EnemySpawner‚ª–¢İ’è‚Å‚·");
            return;
        }
        if (timeLimitEnemyPrefab == null)
        {
            Debug.LogError("“Áê“GPrefab‚ª–¢İ’è‚Å‚·");
            return;
        }

        // “Áê“G‚ğ¶¬
        bool success =
            enemySpawner.TrySpawnSpecialEnemy(
                timeLimitEnemyPrefab
            );

        if (!success)
        {
            Debug.LogWarning(
                "ŠÔØ‚êŒ^‚Ì“G‚Ì¶¬‚É¸”s‚µ‚Ü‚µ‚½"
            );
            return;
        }

        // ¶¬‚É¬Œ÷‚µ‚½ê‡‚Ì‚İ‹L˜^
        hasSpawned = true;
        Debug.Log("ŠÔØ‚êŒ^‚Ì“G‚ªoŒ»‚µ‚Ü‚µ‚½");
    }
}