using UnityEngine;

public class EnemyExpeditionTester : MonoBehaviour
{
    [SerializeField]
    private EnemyExpeditionController expedition;

    [SerializeField]
    private Transform player;

    private void Update()
    {
        EnemyDifficultyManager difficulty =
            EnemyDifficultyManager.Instance;

        if (difficulty == null || expedition == null)
            return;

        // Bキー：出撃開始
        if (Input.GetKeyDown(KeyCode.B))
        {
            difficulty.BeginExpedition();
        }

        // Mキー：マップ生成完了を再現
        if (Input.GetKeyDown(KeyCode.M))
        {
            expedition.OnMapReady(player);
        }

        // Hキー：帰還
        if (Input.GetKeyDown(KeyCode.H))
        {
            expedition.PrepareForReturn();

            difficulty.CompleteExpedition();
        }
    }
}
