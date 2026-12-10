using UnityEngine;

public class EnemySpawnTester : MonoBehaviour
{
    [SerializeField] private EnemySpawner spawner;
    private void Update()
    {
        // AIレベル管理クラスを取得
        EnemyDifficultyManager difficulty =
            EnemyDifficultyManager.Instance;

        if (difficulty == null)
            return;

        // Lキー：AIレベルを上げる
        if (Input.GetKeyDown(KeyCode.L))
        {
            difficulty.IncreaseAILevel();
        }

        // Rキー：AIレベルをリセット
        if (Input.GetKeyDown(KeyCode.R))
        {
            difficulty.ResetAILevel();
        }

        // Kキー：高難易度テスト
        if (Input.GetKeyDown(KeyCode.K))
        {
            difficulty.SetAILevel(100);
        }

        // Pキー：現在のAIレベルで敵を生成
        if (Input.GetKeyDown(KeyCode.P))
        {
            spawner.SpawnEnemies();
        }
    }
}

