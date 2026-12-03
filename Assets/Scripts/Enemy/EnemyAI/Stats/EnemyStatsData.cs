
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
}
