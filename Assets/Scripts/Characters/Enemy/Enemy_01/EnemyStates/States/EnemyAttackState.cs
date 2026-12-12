using UnityEngine;

public class EnemyAttackState : EnemyTrackerState
{
    public EnemyAttackState(StateMachine _stateMachine, string _animBoolName, EnemyController _enemyController) : base(_stateMachine, _animBoolName, _enemyController)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();

        enemyController.EnemyMovement.SetMovement(0);
    }


    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();


    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if (triggerCalled)
        {
            ChangeStateTo(enemyController.EnemyStates.EnemyBattle);
            return;
        }

    }

    public override void OnExit()
    {
        base.OnExit();

        enemyController.EnemyStates.EnemyBattle.ResetAttackCooldown();
    }
}
