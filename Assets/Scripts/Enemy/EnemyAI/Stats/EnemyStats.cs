using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    [Header("基礎ステータスデータ")]
    [SerializeField] private EnemyStatsData baseStats;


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


    private void Awake()
    {
        InitializeStats();
    }


    // ステータスの初期化
    public void InitializeStats()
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

        // 基本ステータス
        MaxHealth = baseStats.maxHealth;
        CurrentHealth = MaxHealth;

        AttackDamage = baseStats.attackDamage;
        MoveSpeed = baseStats.moveSpeed;


        // 索敵ステータス
        DetectionRange = baseStats.detectionRange;
        DetectionAngle = baseStats.detectionAngle;


        // 攻撃ステータス
        AttackRange = baseStats.attackRange;
        WindupTime = baseStats.windupTime;
        ActiveTime = baseStats.activeTime;
        RecoveryTime = baseStats.recoveryTime;


        IsInitialized = true;

        Debug.Log(
            $"{gameObject.name} ステータス初期化完了\n" +
            $"HP: {CurrentHealth}/{MaxHealth}\n" +
            $"攻撃力: {AttackDamage}\n" +
            $"移動速度: {MoveSpeed}",
            this
        );
    }
}
