using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Collider))]
public class InstantKillHitbox : MonoBehaviour
{
    [Header("判定対象")]
    [SerializeField] private LayerMask targetMask;
    private EnemyBrain brain;
    // 同じ対象への多重実行防止
    private readonly HashSet<IInstantKillable> killedTargets
        = new HashSet<IInstantKillable>();

    private void Awake()
    {
        // 親オブジェクトのAI管理クラスを取得
        brain = GetComponentInParent<EnemyBrain>();
        // Triggerの設定
        Collider hitbox = GetComponent<Collider>();
        hitbox.isTrigger = true;
    }

    // 接触開始
    private void OnTriggerEnter(Collider other)
    {
        TryInstantKill(other);
    }
    // 接触継続
    private void OnTriggerStay(Collider other)
    {
        TryInstantKill(other);
    }
    // 即死判定
    private void TryInstantKill(Collider other)
    {
        // 無効状態やAI停止中は処理しない
        if (!isActiveAndEnabled ||
            brain == null ||
            !brain.IsRunning)
        {
            return;
        }
        // 対象レイヤーの確認
        if ((targetMask.value &
            (1 << other.gameObject.layer)) == 0)
        {
            return;
        }
        // 即死処理を持つ対象を取得
        IInstantKillable target =
            other.GetComponentInParent<IInstantKillable>();

        if (target == null)
            return;

        // 多重実行防止
        if (!killedTargets.Add(target))
            return;
        // 即死処理を要求
        target.KillInstantly();
    }

    private void OnDisable()
    {
        killedTargets.Clear();
    }
}