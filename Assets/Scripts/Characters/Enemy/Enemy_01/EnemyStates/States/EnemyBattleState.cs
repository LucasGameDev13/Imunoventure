using UnityEngine;

public class EnemyBattleState : EnemyTrackerState
{
    protected float battleStateTimer = 5f;
    private float attackCooldown = 0.8f;
    private float attackCooldownCounter;

    public EnemyBattleState(StateMachine _stateMachine, string _animBoolName, EnemyController _enemyController) : base(_stateMachine, _animBoolName, _enemyController)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();

        stateTimer = battleStateTimer;
        attackCooldownCounter = 0;
        enemyController.EnemyMovement.SetMovement(0);
    }


    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();


    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if (player == null && stateTimer <= 0)
        {
            ChangeStateTo(enemyController.EnemyStates.EnemyIdle);
            return;
        }


        if (player != null)
        {

            float distance = Vector2.Distance(enemyController.transform.position, player.position);

            if (distance > enemyController.EnemyCombat.BattleStateRange + 0.5f)
            {

                ChangeStateTo(enemyController.EnemyStates.EnemyChase);
                return;
            }

            if (distance <= enemyController.EnemyCombat.AttackStateRange)
            {
                attackCooldownCounter -= Time.deltaTime;

                if (attackCooldownCounter <= 0)
                {
                    ChangeStateTo(enemyController.EnemyStates.EnemyAttack);
                    return;
                }
            }
            else
            {
                attackCooldownCounter = attackCooldown;
            }
        }

        enemyController.EnemyMovement.SetMovement(0);

    }

    public override void OnExit()
    {
        base.OnExit();
    }

    public void ResetAttackCooldown()
    {
        attackCooldownCounter = attackCooldown;
    }
}
