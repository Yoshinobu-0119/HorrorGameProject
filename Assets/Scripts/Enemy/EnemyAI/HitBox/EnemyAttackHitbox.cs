using UnityEngine;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;

[RequireComponent(typeof(BoxCollider))]
public class EnemyAttackHitbox : MonoBehaviour
{
    [Header("判定対象")]
    [SerializeField] private LayerMask targetMask;
    [SerializeField] private LayerMask obstacleMask;

    [Header("攻撃の起点")]
    [SerializeField] private Transform attackOrigin;

    private BoxCollider hitbox;

    private bool isActive;
    private float attackDamage;

    private readonly HashSet<IDamageable> hitTargets
        = new HashSet<IDamageable>();

    public bool IsActive => isActive;

    private void Awake()
    {
        hitbox = GetComponent<BoxCollider>();

        hitbox.isTrigger = true;
        hitbox.enabled = false;
    }

    //攻撃判定かいし
    public void BeginAttack(float damage)
    {
        attackDamage = Mathf.Max(0f, damage);
        //命中記録リセット
        hitTargets.Clear();
        isActive = true;
        CheckHit();
    }

    public void CheckHit()
    {
        if (!isActive || attackOrigin == null) { return; }
        Vector3 center = transform.TransformPoint(hitbox.center);
        Vector3 scale = transform.lossyScale;
        Vector3 halfExtents = Vector3.Scale( hitbox.size * 0.5f,
            new Vector3(
                Mathf.Abs(scale.x),
                Mathf.Abs(scale.y),
                Mathf.Abs(scale.z)
                )
            );

        Collider[] targets = Physics.OverlapBox(
            center,
            halfExtents,
            transform.rotation,
            targetMask,
            QueryTriggerInteraction.Collide
            );

        foreach(Collider target in targets)
        {
            IDamageable damageable =
                target.GetComponentInParent<IDamageable>();
            if (damageable == null) { continue; }
            //多重ヒット防止
            if (hitTargets.Contains(damageable)) { continue; }
            //壁越し攻撃禁止
            if (IsBlocked(target)) { continue; }
            //命中済みとうろく
            hitTargets.Add(damageable);

            //ダメージを渡す★
            damageable.TakeDamage(attackDamage);

            Debug.Log(
                $"{target.name}に攻撃命中：" +
                $"{attackDamage}ダメージ"
                );

        }
    }

    //攻撃終了
    public void EndAttack()
    {
        isActive = false;
        hitTargets.Clear();
    }

    //壁などに遮られているか確認
    private bool IsBlocked(Collider target)
    {
        Vector3 origin = attackOrigin.position;
        Vector3 targetPosition = target.bounds.center;

        return Physics.Linecast(
            origin,
            targetPosition,
            obstacleMask,
            QueryTriggerInteraction.Ignore
            );
    }

    private void OnDisable()
    {
        EndAttack();
    }

    //Sceneビューに攻撃範囲を表示
    private void OnDrawGizmos()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        if (box == null) { return; }
        Matrix4x4 oldMatrix = Gizmos.matrix;
        Gizmos.matrix = transform.localToWorldMatrix;

        Gizmos.color = isActive ? Color.red
            : Color.yellow;

        Gizmos.DrawWireCube(
            box.center,
            box.size
            );

        if (isActive)
        {
            Gizmos.color = new Color(
                1f, 0f, 0f, 0.2f
                );

            Gizmos.DrawCube(
                box.center,
                box.size
                );
        }

        Gizmos.matrix = oldMatrix;
    }
}
