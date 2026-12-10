using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    [Header("基礎ステータスデータ")]
    [SerializeField] private EnemyStatsData baseStats;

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
}
