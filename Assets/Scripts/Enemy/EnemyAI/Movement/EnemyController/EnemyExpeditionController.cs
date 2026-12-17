using UnityEngine;
using UnityEngine.AI;

public class EnemyExpeditionController : MonoBehaviour
{
    [Header("敵生成管理")]
    [SerializeField] private EnemySpawner spawner;


    // 生成命令の重複防止
    private bool hasSpawned = false;

    // マップとNavMeshの構築完了後に呼び出す
    public void OnMapReady(Transform player)
    {
        // 二重生成を防止
        if (hasSpawned)
        {
            Debug.LogWarning(
                "この探索シーンでは生成処理を実行済みです"
            );

            return;
        }

        // Spawnerの確認
        if (spawner == null)
        {
            Debug.LogError("EnemySpawnerが未設定です");
            return;
        }

        // プレイヤーの確認
        if (player == null)
        {
            Debug.LogError("Playerが未設定です");
            return;
        }

        // AIレベル管理クラスの確認
        EnemyDifficultyManager difficulty =
            EnemyDifficultyManager.Instance;

        if (difficulty == null)
        {
            Debug.LogError(
                "EnemyDifficultyManagerが存在しません"
            );

            return;
        }

        // 正式に出撃しているか確認
        if (!difficulty.IsExpeditionActive)
        {
            Debug.LogWarning("出撃が開始されていません");
            return;
        }

        // NavMeshの存在確認
        NavMeshTriangulation navMesh =
            NavMesh.CalculateTriangulation();

        if (navMesh.indices.Length < 3)
        {
            Debug.LogWarning("NavMeshが構築されていません");
            return;
        }

        // プレイヤー参照を設定
        spawner.SetPlayer(player);

        // 生成命令の重複を防止
        hasSpawned = true;

        // 現在のAIレベルで敵を生成
        spawner.SpawnEnemies();

        Debug.Log(
            $"敵生成処理完了：AI Lv.{difficulty.AILevel}" +
            $" / 敵数：{spawner.GetEnemyCount()}"
        );
    }

    // 探索シーンから離れる前に呼び出す
    public void PrepareForReturn()
    {
        if (spawner == null)
            return;

        // 敵AIを停止して全て削除
        spawner.ClearEnemies();

        Debug.Log("帰還に伴う敵の削除完了");
    }
}
