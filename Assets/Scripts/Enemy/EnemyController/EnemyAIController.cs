using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(EnemyBrain))]
[RequireComponent(typeof(EnemySensor))]
[RequireComponent(typeof(NavMeshEnemyMovement))]
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAIController : MonoBehaviour
{
    private EnemyBrain brain;
    private EnemySensor sensor;
    private NavMeshEnemyMovement movement;
    private NavMeshAgent agent;

    // 行動登録用インターフェース
    private IEnemyActionRegistrar actionRegistrar;
    public bool IsInitialized { get; private set; }

    private void Awake()
    {
        brain = GetComponent<EnemyBrain>();
        sensor = GetComponent<EnemySensor>();
        movement = GetComponent<NavMeshEnemyMovement>();
        agent = GetComponent<NavMeshAgent>();

        //敵の種類問わず行動登録用クラスを取得
        actionRegistrar =
            GetComponent<IEnemyActionRegistrar>();
    }

    public void Initialize(Transform player)
    {
        //二重初期化を停止
        if (IsInitialized) { return; }

        if (player == null)
        {
            Debug.LogWarning(
                "EnemyAIController: Playerが設定されていません"
            );
            return;
        }

        if (actionRegistrar == null)
        {
            Debug.LogError("行動登録クラスが存在しません");
            return;
        }

        //プレイヤー参照を設定
        sensor.SetPlayer(player);

        //敵固有の行動を登録
        actionRegistrar.RegisterActions(player);
        IsInitialized = true;
    }

    public void StartAI()
    {
        if (!IsInitialized)
        {
            Debug.LogWarning(
                "敵AIが初期化されていません"
            );
            return;
        }

        if (!agent.isOnNavMesh　|| !agent.isActiveAndEnabled)
        {
            Debug.LogWarning(
                "敵がNavMesh上に配置されていません"
            );
            return;
        }

        sensor.enabled = true;
        brain.StartBrain();
    }

    public void StopAI()
    {
        brain.StopBrain();

        if (agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            movement.Stop();
        }
    }
}
