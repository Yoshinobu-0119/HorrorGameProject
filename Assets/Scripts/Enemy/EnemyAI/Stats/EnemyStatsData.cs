
using UnityEngine;

[CreateAssetMenu(
    fileName = "EnemyStatsData",
    menuName = "Enemy/Stats Data")]
public class EnemyStatsData : ScriptableObject
{
    [Header("基本ステータス")]

    [Min(1f)]
    public float maxHealth = 100f;
    [Min(0f)]
    public float attackDamage = 10f;
    [Min(0f)]
    public float moveSpeed = 3.5f;


    [Header("索敵ステータス")]

    [Min(0f)]
    public float detectionRange = 10f;
    [Range(0f, 360f)]
    public float detectionAngle = 90f;


    [Header("攻撃ステータス")]

    [Min(0f)]
    public float attackRange = 2f;
    [Min(0f)]
    public float windupTime = 0.5f;
    [Min(0.01f)]
    public float activeTime = 0.2f;
    [Min(0f)]
    public float recoveryTime = 1f;


    [Header("AIレベルによる強化率")]
    [Min(0f)]
    public float healthGrowthRate = 0.2f;
    [Min(0f)]
    public float attackGrowthRate = 0.1f;
    [Min(0f)]
    public float speedGrowthRate = 0.03f;
    [Min(0f)]
    public float detectionGrowthRate = 0.02f;

    [Header("強化倍率の上限")]
    [Min(1f)]
    public float maxSpeedMultiplier = 2f;
    [Min(1f)]
    public float maxDetectionMultiplier = 2f;

    [Header("特殊属性")]
    public bool isInvincible = false;
    public bool ignoreObstacles = false;
}
