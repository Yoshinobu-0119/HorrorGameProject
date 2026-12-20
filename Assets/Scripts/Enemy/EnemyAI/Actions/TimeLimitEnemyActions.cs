using UnityEngine;

[RequireComponent(typeof(EnemyBrain))]
[RequireComponent(typeof(EnemySensor))]
[RequireComponent(typeof(NavMeshEnemyMovement))]
[RequireComponent(typeof(EnemyStats))]
public class TimeLimitEnemyActions : MonoBehaviour,IEnemyActionRegistrar
{
    private EnemyBrain brain;
    private EnemySensor sensor;
    private IEnemyMovement movement;
    private EnemyStats stats;
    // s“®‚Ì“ñd“o˜^–h~
    private bool actionsRegistered;

    private void Awake()
    {
        brain = GetComponent<EnemyBrain>();
        sensor = GetComponent<EnemySensor>();
        movement = GetComponent<NavMeshEnemyMovement>();
        stats = GetComponent<EnemyStats>();
    }

    // ŠÔØ‚êŒ^‚Ì“Gê—p‚Ìs“®“o˜^
    public void RegisterActions(Transform player)
    {
        // “ñd“o˜^–h~
        if (actionsRegistered)
            return;
        // ƒXƒe[ƒ^ƒX‚Ì‰Šú‰»Šm”F
        if (stats == null || !stats.IsInitialized)
            return;
        // ƒvƒŒƒCƒ„[QÆ‚ÌŠm”F
        if (player == null)
            return;
        // Šù‘¶‚Ì’ÇÕs“®‚ğÄ—˜—p
        ChaseAction chase = new ChaseAction(
            movement,
            sensor,
            player
        );
        // s“®‚ğ“o˜^
        brain.RegisterAction(chase);
        actionsRegistered = true;

        Debug.Log(
            $"{gameObject.name}F“Áê“G‚Ìs“®“o˜^Š®—¹",
            this
        );
    }
}