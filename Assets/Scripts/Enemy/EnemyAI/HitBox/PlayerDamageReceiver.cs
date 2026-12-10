using UnityEngine;

public class PlayerDamageReceiver : MonoBehaviour,IDamageable
{
    [Header("プレイヤーデータ管理")]
    [SerializeField]
    private PlayerDateManager playerDateManager;
    // 受けたダメージの合計
    public float totalDamage = 0f;
    //敵からダメージを受け取る
    public void TakeDamage(float damage)
    {

        if (playerDateManager == null)
        {
            Debug.LogError(
                "PlayerDateManagerが設定されていません"
            );
            return;
        }
        Debug.Log(
            $"今回のダメージ：{damage} " +
            $"累計ダメージ：{totalDamage}"
        );

        //よびだし
        playerDateManager.HealthDamege(damage);
    }
}
