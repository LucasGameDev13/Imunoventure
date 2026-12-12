using UnityEngine;

public class EnemyChaseState : EnemyTrackerState
{
    public EnemyChaseState(StateMachine _stateMachine, string _animBoolName, EnemyController _enemyController) : base(_stateMachine, _animBoolName, _enemyController)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();
    }


    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if (player == null)
        {
            ChangeStateTo(enemyController.EnemyStates.EnemyIdle);
            return;
        }


        enemyController.EnemyMovement.MovementSpeedMultiplier = Mathf.MoveTowards(
                                                                        enemyController.EnemyMovement.MovementSpeedMultiplier,
                                                                        1f,
                                                                        Time.deltaTime * 2f
                                                                        );

        float distance = Vector2.Distance(enemyController.transform.position, player.position);

        if (distance <= enemyController.EnemyCombat.BattleStateRange)
        {
            ChangeStateTo(enemyController.EnemyStates.EnemyBattle);
            return;
        }

        enemyController.EnemyMovement.SetMovement(enemyController.EnemyMovement.MovementSpeedMultiplier);

    }

    public override void OnExit()
    {
        base.OnExit();

        enemyController.EnemyMovement.MovementSpeedMultiplier = enemyController.EnemyMovement.MovementSpeedMultiplierDefault;
    }
}
