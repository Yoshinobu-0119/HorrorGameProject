

using UnityEngine;

[RequireComponent(typeof(EnemyBrain))]
[RequireComponent(typeof(EnemySensor))]
[RequireComponent(typeof(NavMeshEnemyMovement))]
[RequireComponent(typeof(EnemyStats))]
public class NormalEnemyActions : MonoBehaviour, IEnemyActionRegistrar
{
    [Header("èÑâÒê›íË")]
    [SerializeField] private float patrolRadius = 10f;
    [SerializeField] private float waitTime = 1f;

    [Header("ë{çıê›íË")]
    [SerializeField] private float searchDuration = 5f;

    [Header("çUåÇîªíËê›íË")]
    [SerializeField] private EnemyAttackHitbox attackHitbox;

    private EnemyBrain brain;
    private EnemySensor sensor;
    private IEnemyMovement movement;

    private EnemyStats stats;

    private bool actionsRegistered;

    private void Awake()
    {
        brain = GetComponent<EnemyBrain>();
        sensor = GetComponent<EnemySensor>();
        movement = GetComponent<NavMeshEnemyMovement>();
        stats = GetComponent<EnemyStats>();
    }

    public void RegisterActions(Transform player)
    {
        if (actionsRegistered) { return; }
        if (stats == null || !stats.IsInitialized) { return; }

        if (attackHitbox != null)
        {
            AttackAction attack = new AttackAction(
                movement,
                sensor,
                transform,
                player,
                stats.AttackRange,
                stats.WindupTime,
                stats.ActiveTime,
                stats.RecoveryTime,
                attackHitbox,
                stats.AttackDamage
                );

            brain.RegisterAction(attack);
        }
        else
        {
            Debug.LogError("çUåÇHitboxÇ™ê›íËÇ≥ÇÍÇƒÇ¢Ç‹ÇπÇÒ");
        }

        PatrolAction patrol = new PatrolAction(
            movement,
            patrolRadius,
            waitTime
        );

        SearchAction search = new SearchAction(
            movement,
            sensor,
            searchDuration
        );

        ChaseAction chase = new ChaseAction(
            movement,
            sensor,
            player
        );

        brain.RegisterAction(patrol);
        brain.RegisterAction(search);
        brain.RegisterAction(chase);

        actionsRegistered = true;

    }
}