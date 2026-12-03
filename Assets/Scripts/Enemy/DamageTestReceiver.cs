using UnityEngine;

public class DamageTestReceiver : MonoBehaviour,IDamageable
{
    // 攻撃を受けた回数
    public int hitCount = 0;

    // 受けたダメージの合計
    public float totalDamage = 0f;

    public void TakeDamage(float damage)
    {
        hitCount++;

        totalDamage += damage;

        Debug.Log(
            $"被弾回数：{hitCount}回 " +
            $"今回のダメージ：{damage} " +
            $"累計ダメージ：{totalDamage}"
        );
    }
}
