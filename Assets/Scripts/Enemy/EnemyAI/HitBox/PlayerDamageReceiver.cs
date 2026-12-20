using UnityEngine;

public class PlayerDamageReceiver : MonoBehaviour,
    IDamageable,
    IInstantKillable
{
    [Header("プレイヤーデータ管理")]
    [SerializeField]
    private PlayerDateManager playerDateManager;

    // 受けたダメージの合計
    public float totalDamage = 0f;

    // 通常ダメージの受け取り
    public void TakeDamage(float damage)
    {
        if (playerDateManager == null)
        {
            Debug.LogError(
                "PlayerDateManagerが設定されていません",
                this
            );
            return;
        }

        // 死亡済みの場合は処理しない
        if (playerDateManager.currentHp <= 0f)
            return;

        // 不正なダメージ値を除外
        if (damage <= 0f ||
            float.IsNaN(damage) ||
            float.IsInfinity(damage))
        {
            return;
        }

        // 実際に失うHPを累計に加算
        totalDamage += Mathf.Min(
            damage,
            playerDateManager.currentHp
        );

        Debug.Log(
            $"今回のダメージ：{damage}\n" +
            $"累計ダメージ：{totalDamage}",
            this
        );

        // プレイヤー側のダメージ処理
        playerDateManager.HealthDamege(damage);
    }

    // 即死処理の受け取り
    public void KillInstantly()
    {
        if (playerDateManager == null)
        {
            Debug.LogError(
                "PlayerDateManagerが設定されていません",
                this
            );
            return;
        }

        // 死亡済みなら処理しない
        if (playerDateManager.currentHp <= 0f)
            return;

        // 現在HPを取得
        float instantKillDamage =
            playerDateManager.currentHp;

        Debug.Log(
            $"即死処理実行：{instantKillDamage}",
            this
        );

        // 既存のダメージ処理を再利用
        TakeDamage(instantKillDamage);
    }
}