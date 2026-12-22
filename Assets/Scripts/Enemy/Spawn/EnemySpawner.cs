using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("生成設定")]
    [SerializeField]
    private List<EnemySpawnSetting> enemySettings
    = new List<EnemySpawnSetting>();
    [SerializeField] private Transform player;

    [Header("安全確認")]
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private int maxAttempts = 50;
    [SerializeField] private float sampleDistance = 0.5f;
    [SerializeField] private float minPlayerDistance = 5f;
    [SerializeField] private float safetyMargin = 0.1f;

    [Header("生成数制限")]
    [SerializeField, Min(1)]
    private int maxTotalSpawnCount = 12;

    private readonly List<EnemyAIController> spawnedEnemies
        = new List<EnemyAIController>();

    //現在の数を取得
    public int GetEnemyCount()
    {
        RemoveDestroyedEnemies();
        return spawnedEnemies.Count;
    }

    // 外部からプレイヤー参照を設定する
    public void SetPlayer(Transform target)
    {
        player = target;
    }

    //外部から敵の生産を開始する     
    public void SpawnEnemies()
    {
        if (player == null)
        {
            Debug.LogWarning("Playerが未設定です");
            return;
        }

        if (enemySettings == null ||
            enemySettings.Count == 0)
        {
            return;
        }

        if (EnemyDifficultyManager.Instance == null)
        {
            Debug.LogError(
                "EnemyDifficultyManagerが存在しません"
            );

            return;
        }

        // 現在追加できる敵の数
        int spawnLimit = GetAvailableSpawnCount();

        if (spawnLimit <= 0)
        {
            Debug.LogWarning("敵の同時存在数が上限に達しています");
            return;
        }

        // 今回使用するAIレベル
        int currentAILevel =
            EnemyDifficultyManager.Instance.AILevel;

        // NavMesh情報を取得
        NavMeshTriangulation navMesh =
            NavMesh.CalculateTriangulation();

        if (navMesh.indices.Length < 3)
        {
            Debug.LogWarning("NavMeshが存在しません");
            return;
        }

        Physics.SyncTransforms();

        // 種類ごとの生成予定数
        int[] remainingCounts =
            new int[enemySettings.Count];

        for (int i = 0; i < enemySettings.Count; i++)
        {
            EnemySpawnSetting setting = enemySettings[i];

            if (setting == null)
                continue;

            remainingCounts[i] =
                setting.CalculateSpawnCount(currentAILevel);
        }

        // 生成要求数と実際の成功数
        int requestedCount = 0;
        int successCount = 0;

        // 全体の上限まで生成
        while (requestedCount < spawnLimit)
        {
            bool hasRemaining = false;

            // 各種類を順番に1体ずつ生成
            for (int i = 0; i < enemySettings.Count; i++)
            {
                if (requestedCount >= spawnLimit)
                    break;

                if (remainingCounts[i] <= 0)
                    continue;

                EnemySpawnSetting setting =
                    enemySettings[i];

                // 生成結果を取得
                bool success = SpawnEnemy(
                    setting.enemyPrefab,
                    navMesh,
                    currentAILevel
                );

                if (success)
                {
                    successCount++;
                }

                remainingCounts[i]--;
                requestedCount++;

                hasRemaining = true;
            }

            if (!hasRemaining)
                break;
        }

        // 生成結果を表示
        Debug.Log(
            $"AI Lv.{currentAILevel}\n" +
            $"生成要求数：{requestedCount}体\n" +
            $"生成成功数：{successCount}体\n" +
            $"生成失敗数：{requestedCount - successCount}体\n" +
            $"現在の敵数：{GetEnemyCount()}体"
        );
    }

    // 特殊イベント用の敵を1体生成する
    public bool TrySpawnSpecialEnemy(GameObject prefab)
    {
        if (prefab == null)
        {
            Debug.LogError("特殊敵Prefabが未設定です");
            return false;
        }

        if (player == null)
        {
            Debug.LogError("Playerが未設定です");
            return false;
        }

        // NavMesh情報を取得
        NavMeshTriangulation navMesh =
            NavMesh.CalculateTriangulation();

        if (navMesh.indices.Length < 3)
        {
            Debug.LogWarning("NavMeshが存在しません");
            return false;
        }
        Physics.SyncTransforms();

        // AIレベル1で特殊敵を生成
        bool success = SpawnEnemy(
            prefab,
            navMesh,
            1
        );

        return success;
    }

    public void StartAllEnemies()
    {
        RemoveDestroyedEnemies();
        foreach(EnemyAIController enemy in spawnedEnemies)
        {
            if (!enemy.isActiveAndEnabled) { continue; }
            enemy.StartAI();
        }
    }

    public int GetAvailableSpawnCount()
    {
        int currentCount = GetEnemyCount();

        return Mathf.Max(
            0,
            maxTotalSpawnCount - currentCount
        );
    }

    public void ClearEnemies()
    {
        RemoveDestroyedEnemies();
        int removedCount = spawnedEnemies.Count;
        foreach(EnemyAIController enemy in spawnedEnemies)
        {
            enemy.StopAI();
            enemy.gameObject.SetActive(false);
            Destroy(enemy.gameObject);
        }
        spawnedEnemies.Clear();
    }

    public void StopAllEnemies()
    {
        RemoveDestroyedEnemies();
        foreach(EnemyAIController enemy in spawnedEnemies)
        {
            enemy.StopAI();
        }
    }

    private bool SpawnEnemy(
        GameObject prefab,
        NavMeshTriangulation navMesh,
        int aiLevel)
    {
        CapsuleCollider capsule =
        prefab.GetComponent<CapsuleCollider>();

        NavMeshAgent prefabAgent =
            prefab.GetComponent<NavMeshAgent>();

        // Prefabの構成確認
        if (capsule == null ||
            prefabAgent == null ||
            prefab.GetComponent<EnemyAIController>() == null)
        {
            Debug.LogWarning("敵Prefabの構成が不正です");
            return false;
        }

        if (capsule.direction != 1)
        {
            Debug.LogWarning("CapsuleColliderの方向が不正です");
            return false;
        }

        NavMeshQueryFilter filter = new NavMeshQueryFilter
        {
            agentTypeID = prefabAgent.agentTypeID,
            areaMask = prefabAgent.areaMask
        };

        for (int i = 0; i < maxAttempts; i++)
        {
            Vector3 candidate =
                GetRandomNavMeshPoint(navMesh);

            // NavMesh上の位置を確認
            if (!NavMesh.SamplePosition(
                candidate,
                out NavMeshHit hit,
                sampleDistance,
                filter))
            {
                continue;
            }

            Vector3 spawnPosition = hit.position;

            // プレイヤーとの距離確認
            if (Vector3.Distance(
                spawnPosition,
                player.position) < minPlayerDistance)
            {
                continue;
            }

            // 壁や障害物との重なり確認
            if (!IsSafePosition(
                spawnPosition,
                capsule,
                prefabAgent))
            {
                continue;
            }

            // 敵を生成
            GameObject enemy = Instantiate(
                prefab,
                spawnPosition,
                Quaternion.identity
            );

            EnemyAIController controller =
                enemy.GetComponent<EnemyAIController>();
            NavMeshAgent agent =
                enemy.GetComponent<NavMeshAgent>();

            // NavMesh上に配置されているか確認
            if (!agent.isActiveAndEnabled ||
                !agent.isOnNavMesh)
            {
                enemy.SetActive(false);
                Destroy(enemy);
                continue;
            }
            //初期化
            controller.Initialize(player, aiLevel);

            if (!controller.IsInitialized)
            {
                enemy.SetActive(false);
                Destroy(enemy);
                return false;
            }
            controller.StartAI();
            EnemyBrain brain =
                enemy.GetComponent<EnemyBrain>();

            if (brain == null || !brain.IsRunning)
            {
                controller.StopAI();

                enemy.SetActive(false);
                Destroy(enemy);

                Debug.LogWarning("敵AIの起動に失敗しました");

                return false;
            }

            // 生成に成功した敵をリストに登録
            spawnedEnemies.Add(controller);
            Physics.SyncTransforms();

            Debug.Log(
                $"{enemy.name} 生成成功 : AI Lv.{aiLevel}"
            );

            return true;
        }

        Debug.LogWarning(
            "安全なスポーン位置が見つかりませんでした"
        );

        return false;
    }

    private Vector3 GetRandomNavMeshPoint(
        NavMeshTriangulation navMesh)
    {
        int triangleIndex = Random.Range(
            0,
            navMesh.indices.Length / 3
        ) * 3;

        Vector3 a = navMesh.vertices[
            navMesh.indices[triangleIndex]];
        Vector3 b = navMesh.vertices[
            navMesh.indices[triangleIndex + 1]];
        Vector3 c = navMesh.vertices[
            navMesh.indices[triangleIndex + 2]];

        float u = Random.value;
        float v = Random.value;

        if (u + v > 1f)
        {
            u = 1f - u;
            v = 1f - v;
        }

        return a + (b - a) * u + (c - a) * v;
    }

    // 敵の大きさを考慮した衝突確認
    private bool IsSafePosition(
        Vector3 position,
        CapsuleCollider capsule,
        NavMeshAgent agent)
    {
        Vector3 scale = capsule.transform.lossyScale;

        float radius = capsule.radius *
            Mathf.Max(
                Mathf.Abs(scale.x),
                Mathf.Abs(scale.z)
            );

        float height = Mathf.Max(
            capsule.height * Mathf.Abs(scale.y),
            radius * 2f
        );

        Vector3 center = position +
            Vector3.up * agent.baseOffset +
            Vector3.Scale(capsule.center, scale);

        float halfSegment =
            Mathf.Max(0f, height / 2f - radius);
        Vector3 top =
            center + Vector3.up * halfSegment;
        Vector3 bottom =
            center - Vector3.up * halfSegment;

        bool blocked = Physics.CheckCapsule(
            top,
            bottom,
            radius + safetyMargin,
            obstacleMask,
            QueryTriggerInteraction.Ignore
        );

        return !blocked;
    }
    private void RemoveDestroyedEnemies()
    {
        spawnedEnemies.RemoveAll(enemy => enemy == null);
    }
}
