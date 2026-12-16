using UnityEngine;

public class EnemySpawnTester : MonoBehaviour
{
    [SerializeField] private EnemySpawner spawner;

    private void Update()
    {
        if (spawner == null)
            return;

        EnemyDifficultyManager difficulty =
            EnemyDifficultyManager.Instance;

        // AIレベル関連
        if (difficulty != null)
        {
            // L：レベル上昇
            if (Input.GetKeyDown(KeyCode.L))
            {
                difficulty.IncreaseAILevel();
            }

            // R：レベルリセット
            if (Input.GetKeyDown(KeyCode.R))
            {
                difficulty.ResetAILevel();
            }

            // K：高難易度テスト
            if (Input.GetKeyDown(KeyCode.K))
            {
                difficulty.SetAILevel(100);
            }
        }

        // P：敵を生成
        if (Input.GetKeyDown(KeyCode.P))
        {
            spawner.SpawnEnemies();
        }

        // O：全敵停止
        if (Input.GetKeyDown(KeyCode.O))
        {
            spawner.StopAllEnemies();
        }

        // I：全敵再開
        if (Input.GetKeyDown(KeyCode.I))
        {
            spawner.StartAllEnemies();
        }

        // Delete：全敵削除
        if (Input.GetKeyDown(KeyCode.Delete))
        {
            spawner.ClearEnemies();
        }

        // C：現在の敵数確認
        if (Input.GetKeyDown(KeyCode.C))
        {
            Debug.Log(
                $"現在の敵数：{spawner.GetEnemyCount()}体"
            );
        }
    }
}

