using UnityEngine;

public class AttackAction : IEnemyAction
{
    //UŒ‚‚ğÅ—Dæ
    public int Priority => 100;

    private readonly IEnemyMovement movement;
    private readonly EnemySensor sensor;
    private readonly EnemyAttackHitbox hitbox;

    private readonly Transform enemy;
    private readonly Transform player;

    //UŒ‚İ’è
    private readonly float attackRange;
    private readonly float windupTime;
    private readonly float activeTime;
    private readonly float recoveryTime;
    //‰¼‚ÌUŒ‚—Í
    private readonly float attackDamage;

    //Œ»İ‚ÌUŒ‚ó‘Ô
    private AttackPhase phase = AttackPhase.Idle;

    private float phaseTimer;
    private bool isAttacking;

    public AttackPhase CurrentPhase => phase;

    public AttackAction(
        IEnemyMovement movement,
        EnemySensor sensor,
        Transform enemy,
        Transform player,
        float attackRange,
        float windupTime,
        float activeTime,
        float recoveryTime,
        EnemyAttackHitbox hitbox,
        float attackDamage)
    {
        this.movement = movement;
        this.sensor = sensor;
        this.enemy = enemy;
        this.player = player;
        this.attackRange = attackRange;
        this.windupTime = windupTime;
        this.activeTime = activeTime;
        this.recoveryTime = recoveryTime;
        this.hitbox = hitbox;
        this.attackDamage = attackDamage;
    }

    //UŒ‚‰Â”\‚©”»’è
    public bool CanExecute()
    {
        if (player == null) { return false; }
        //UŒ‚“r’†‚Ís“®‚ğˆÛ‚·‚é
        if (isAttacking) { return true; }
        //ƒvƒŒƒCƒ„[‚ªŒ©‚¦‚Ä‚È‚©‚Á‚½‚çUŒ‚‚µ‚È‚¢
        if (!sensor.CanSeePlayer) { return false; }

        float Distance = Vector3.Distance(
            enemy.position,
            player.position
            );

        return Distance <= attackRange;
    }

    //UŒ‚s“®ŠJn
    public void Enter()
    {
        if (player == null) { return; }
        BeginAttack();
    }

    //‚±‚¤‚°‚«‚¿‚ã‚¤
    public void Execute()
    {
        if (player == null)
        {
            hitbox.EndAttack();
            isAttacking = false;
            phase = AttackPhase.Idle;
            return;
        }

        //‚Ü‚¦‚ÌUŒ‚‚ªI—¹‚µ‚Ä‚¢‚éê‡
        if (!isAttacking)
        {
            //‰Â”\‚È‚çÄUŒ‚
            if (CanExecute())
            {
                BeginAttack();
            }
            return;
        }
        phaseTimer += Time.deltaTime;

        switch(phase)
        {
            case AttackPhase.Windup:
                if (phaseTimer >= windupTime)
                {
                    ChangePhase(AttackPhase.Active);
                    hitbox.BeginAttack(attackDamage);
                    Debug.Log("UŒ‚”»’èŠJn");
                }
                break;
            case AttackPhase.Active:
                if (phaseTimer >= activeTime)
                {
                    hitbox.EndAttack();
                    ChangePhase(AttackPhase.Recovery);
                    Debug.Log("UŒ‚”»’èI—¹‚µ‚ÄAd’¼’†");
                }
                else
                {
                    hitbox.CheckHit();
                }
                    break;
            case AttackPhase.Recovery:
                if (phaseTimer >= recoveryTime)
                {
                    ChangePhase(AttackPhase.Idle);
                    isAttacking = false;
                    Debug.Log("UŒ‚s“®I—¹");
                }
                break;
        }
    }

    //UŒ‚s“®I—¹‚©’†’f
    public void Exit()
    {
        hitbox.EndAttack();

        isAttacking = false;
        phaseTimer = 0f;
        phase = AttackPhase.Idle;
        movement.Stop();
        Debug.Log("UŒ‚s“®‚©‚ç—£’E");
    }

    //UŒ‚ŠJn
    private void BeginAttack()
    {
        movement.Stop();
        FacePlayer();
        isAttacking = true;
        ChangePhase(AttackPhase.Windup);
        Debug.Log("—\”õ“®ìŠJn");
    }

    //ó‘Ô•ÏX
    private void ChangePhase(AttackPhase nextPhase)
    {
        phase = nextPhase;
        phaseTimer = 0f;
    }

    //ƒvƒŒƒCƒ„[‚Ì•ûŒü‚ğŒü‚­
    private void FacePlayer()
    {
        Vector3 direction =
            player.position - enemy.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            enemy.rotation =
                Quaternion.LookRotation(direction);
        }
    }
}
