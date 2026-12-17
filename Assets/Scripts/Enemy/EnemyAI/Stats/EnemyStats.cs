using UnityEngine;

public class EnemyStats : MonoBehaviour,IDamageable
{
    [Header("基礎ステータスデータ")]
    [SerializeField] private EnemyStatsData baseStats;

    // HPが0になっている
    public bool IsDead =>
        IsInitialized && CurrentHealth <= 0f;

    public int AILevel { get; private set; }

    // 基本ステータス
    public float MaxHealth { get; private set; }
    public float CurrentHealth { get; private set; }
    public float AttackDamage { get; private set; }
    public float MoveSpeed { get; private set; }


    // 索敵ステータス
    public float DetectionRange { get; private set; }
    public float DetectionAngle { get; private set; }


    // 攻撃ステータス
    public float AttackRange { get; private set; }
    public float WindupTime { get; private set; }
    public float ActiveTime { get; private set; }
    public float RecoveryTime { get; private set; }


    // 初期化状態
    public bool IsInitialized { get; private set; }

    //無敵かどうか
    public bool IsInvincible { get; private set; }

    // 遮蔽物を無視して感知するか
    public bool IgnoreObstacles { get; private set; }

    // ステータスの初期化
    public void InitializeStats(int aiLevel = 1)
    {
        // 二重初期化を防止
        if (IsInitialized)
            return;

        if (baseStats == null)
        {
            Debug.LogError(
                "基礎ステータスが設定されていません",
                this
            );

            return;
        }

        AILevel = Mathf.Max(1, aiLevel);
        //１レベルから何レべ上昇したか
        int levelOffset = AILevel - 1;

        //基礎ステ計算
        MaxHealth = CalculateStat(
            baseStats.maxHealth,
            baseStats.healthGrowthRate,
            levelOffset
            );
        CurrentHealth = MaxHealth;

        AttackDamage = CalculateStat(
            baseStats.attackDamage,
            baseStats.attackGrowthRate,
            levelOffset);

        //移動速度の計算（上限あり）
        MoveSpeed = CalculateStat(
            baseStats.moveSpeed,
            baseStats.speedGrowthRate,
            levelOffset,
            baseStats.maxSpeedMultiplier
            );

        //索敵距離の計算（上限あり）
        DetectionRange = CalculateStat(
            baseStats.detectionRange,
            baseStats.detectionGrowthRate,
            levelOffset,
            baseStats.maxDetectionMultiplier
            );

        // 特殊属性の反映
        IsInvincible = baseStats.isInvincible;
        IsInvincible = baseStats.isInvincible;
        IgnoreObstacles = baseStats.ignoreObstacles;

        //強化しないステータス
        DetectionAngle = baseStats.detectionAngle;

        AttackRange = baseStats.attackRange;
        WindupTime = baseStats.windupTime;
        ActiveTime = baseStats.activeTime;
        RecoveryTime = baseStats.recoveryTime;

        IsInitialized = true;
        Debug.Log(
            $"{gameObject.name} ステータス初期化完了\n" +
            $"AI Level: {AILevel}\n" +
            $"HP: {CurrentHealth}/{MaxHealth}\n" +
            $"攻撃力: {AttackDamage:F2}\n" +
            $"移動速度: {MoveSpeed:F2}\n" +
            $"索敵距離: {DetectionRange:F2}",
            this
            );
    }

    // ダメージを受け取る処理
    public void TakeDamage(float damage)
    {
        // 初期化前、または死亡済みなら処理しない
        if (!IsInitialized || IsDead || IsInvincible) { return; }

        // 不正なダメージ値を除外
        if (damage <= 0f ||
            float.IsNaN(damage) ||
            float.IsInfinity(damage))
        {
            return;
        }

        // HPを減少させる（最低値は0）
        CurrentHealth = Mathf.Max(
            0f,
            CurrentHealth - damage
        );

        Debug.Log(
            $"[{gameObject.name}] " +
            $"{damage}ダメージを受けました\n" +
            $"現在HP：{CurrentHealth}/{MaxHealth}"
        );

        // HPが0になった場合
        if (IsDead)
        {
            Die();
        }
    }


    //共通ステ計算
    private float CalculateStat(
        float baseValue,
        float growthRate,
        int levelOffset,
        float maxMultiplier = float.MaxValue)
    {

        double multiplier =
            1.0 + (double)growthRate * levelOffset;

        multiplier = System.Math.Min(
            multiplier,
            maxMultiplier
            );

        double result = baseValue * multiplier;

        //範囲越え防止
        return (float)System.Math.Min(
            result,
            float.MaxValue
            );

    }

    // 敵の死亡処理
    private void Die()
    {
        Debug.Log($"{gameObject.name} が死亡しました");

        // AI管理クラスを取得
        EnemyAIController controller =
            GetComponent<EnemyAIController>();

        // AI・移動・攻撃を停止
        if (controller != null)
        {
            controller.StopAI();
        }

        // 敵を即座に無効化
        gameObject.SetActive(false);

        // 敵オブジェクトを削除
        Destroy(gameObject);
    }
}
