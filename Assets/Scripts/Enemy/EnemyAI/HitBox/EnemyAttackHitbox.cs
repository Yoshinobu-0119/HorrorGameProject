using UnityEngine;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;

[RequireComponent(typeof(BoxCollider))]
public class EnemyAttackHitbox : MonoBehaviour
{
    [Header("”»’è‘ÎÛ")]
    [SerializeField] private LayerMask targetMask;
    [SerializeField] private LayerMask obstacleMask;

    [Header("UŒ‚‚Ì‹N“_")]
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

    //UŒ‚”»’è‚©‚¢‚µ
    public void BeginAttack(float damage)
    {
        attackDamage = Mathf.Max(0f, damage);
        //–½’†‹L˜^ƒŠƒZƒbƒg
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
            //‘½dƒqƒbƒg–h~
            if (hitTargets.Contains(damageable)) { continue; }
            //•Ç‰z‚µUŒ‚‹Ö~
            if (IsBlocked(target)) { continue; }
            //–½’†Ï‚İ‚Æ‚¤‚ë‚­
            hitTargets.Add(damageable);

            //ƒ_ƒ[ƒW‚ğ“n‚·š
            damageable.TakeDamage(attackDamage);


        }
    }

    //UŒ‚I—¹
    public void EndAttack()
    {
        isActive = false;
        hitTargets.Clear();
    }

    //•Ç‚È‚Ç‚ÉÕ‚ç‚ê‚Ä‚¢‚é‚©Šm”F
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

    //Sceneƒrƒ…[‚ÉUŒ‚”ÍˆÍ‚ğ•\¦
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
