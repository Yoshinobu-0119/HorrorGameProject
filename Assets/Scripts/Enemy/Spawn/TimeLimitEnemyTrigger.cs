using UnityEngine;

public class TimeLimitEnemyTrigger : MonoBehaviour
{
    [Header("時間管理")]
    [SerializeField] private DrawGameTime gameTimer;

    [Header("特殊敵生成")]
    [SerializeField]
    private TimeLimitEnemySpawner timeLimitSpawner;

    [Header("生成失敗時の再試行間隔")]
    [SerializeField, Min(0.1f)]
    private float retryInterval = 1f;

    private float nextAttemptTime;

    private void Awake()
    {
        if (gameTimer == null || timeLimitSpawner == null)
        {
            Debug.LogError(
                "時間切れ敵の生成に必要な参照が未設定です",
                this
            );
            enabled = false;
        }
    }

    private void Update()
    {
        // 生成済みなら処理しない
        if (timeLimitSpawner.HasSpawned)
            return;

        // 出撃中か確認
        EnemyDifficultyManager difficulty =
            EnemyDifficultyManager.Instance;

        if (difficulty == null ||
            !difficulty.IsExpeditionActive)
        {
            return;
        }

        // 制限時間内なら生成しない
        if (gameTimer.countDownTime > 0f)
            return;
        // 再試行間隔の確認
        if (Time.time < nextAttemptTime)
            return;
        nextAttemptTime =
            Time.time + Mathf.Max(0.1f, retryInterval);
        // 特殊敵の生成要求
        timeLimitSpawner.OnTimeLimitReached();
    }
}
