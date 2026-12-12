using UnityEngine;

public class EnemyWalkState : EnemyGroundState
{
    public EnemyWalkState(StateMachine _stateMachine, string _animBoolName, EnemyController _enemyController) : base(_stateMachine, _animBoolName, _enemyController)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();
    }


    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();

        if (enemyController.EnemyCollision.IsWallChecked() || !enemyController.EnemyCollision.IsGroundChecked())
        {
            enemyController.EnemyMovement.HandleOnlyFlip();
            ChangeStateTo(enemyController.EnemyStates.EnemyIdle);
            return;
        }

        enemyController.EnemyMovement.SetMovement(enemyController.EnemyMovement.MovementSpeedMultiplier);
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

    }

    public override void OnExit()
    {
        base.OnExit();
    }
}
