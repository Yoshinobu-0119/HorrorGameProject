using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(EnemyBrain))]
[RequireComponent(typeof(EnemySensor))]
[RequireComponent(typeof(NavMeshEnemyMovement))]
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(EnemyStats))]
public class EnemyAIController : MonoBehaviour
{
    private EnemyBrain brain;
    private EnemySensor sensor;
    private NavMeshEnemyMovement movement;
    private NavMeshAgent agent;

    //ステータス管理
    private EnemyStats stats;
    // 行動登録用インターフェース
    private IEnemyActionRegistrar actionRegistrar;
    public bool IsInitialized { get; private set; }

    private void Awake()
    {
        brain = GetComponent<EnemyBrain>();
        sensor = GetComponent<EnemySensor>();
        movement = GetComponent<NavMeshEnemyMovement>();
        agent = GetComponent<NavMeshAgent>();
        stats = GetComponent<EnemyStats>();

        //敵の種類問わず行動登録用クラスを取得
        actionRegistrar =
            GetComponent<IEnemyActionRegistrar>();
        sensor.enabled = false;
    }

    public void Initialize(
        Transform player,
        int aiLevel = 1)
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

        //ステータスの初期化
        stats.InitializeStats(aiLevel);
        if (!stats.IsInitialized) { return; }
        //ステータスを既存システムに反映
        ApplyStats();
        //プレイヤー参照を設定
        sensor.SetPlayer(player);
        //敵固有の行動を登録
        actionRegistrar.RegisterActions(player);
        IsInitialized = true;
    }

    //ステータスをシステムに反映
    private void ApplyStats()
    {
        //移動速度
        agent.speed = stats.MoveSpeed;
        //索敵能力
        sensor.ApplyStats(stats);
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
        sensor.enabled = false;

        if (agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            movement.Stop();
        }
    }
}
