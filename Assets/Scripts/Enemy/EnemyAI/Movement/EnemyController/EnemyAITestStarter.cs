using UnityEngine;

public class EnemyAITestStarter : MonoBehaviour
{
    [SerializeField] private EnemyAIController enemy;
    [SerializeField] private Transform player;

    private void Start()
    {
        if (enemy == null)
        {
            Debug.LogError("Enemyが未設定です", this);
            return;
        }

        if (player == null)
        {
            Debug.LogError("Playerが未設定です", this);
            return;
        }

        // 参照している敵の情報
        Debug.Log(
            $"テスト対象：{enemy.gameObject.name}\n" +
            $"シーン上のオブジェクト：{enemy.gameObject.scene.IsValid()}\n" +
            $"有効状態：{enemy.gameObject.activeInHierarchy}",
            enemy
        );

        // 行動登録クラスの取得テスト
        IEnemyActionRegistrar registrar =
            enemy.GetComponent<IEnemyActionRegistrar>();

        if (registrar == null)
        {
            Debug.LogError(
                "テスト：行動登録クラスの取得失敗",
                enemy
            );
            return;
        }

        Debug.Log(
            $"テスト：行動登録クラスの取得成功 " +
            registrar.GetType().Name,
            enemy
        );

        // AIの初期化
        enemy.Initialize(player);

        // 初期化に成功した場合のみ起動
        if (enemy.IsInitialized)
        {
            enemy.StartAI();
        }
    }
}