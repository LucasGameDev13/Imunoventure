using UnityEngine;

public class EnemyIdleState : EnemyGroundState
{
    protected float stateTimerCounting = 3f;
    public EnemyIdleState(StateMachine _stateMachine, string _animBoolName, EnemyController _enemyController) : base(_stateMachine, _animBoolName, _enemyController)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();

        stateTimer = stateTimerCounting;

        enemyController.EnemyMovement.SetMovement(0);

        CheckWallOrGap();
    }


    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();

        CheckWallOrGap();

    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if (stateTimer < 0 && enemyController.EnemyCollision.IsGroundChecked())
        {
            ChangeStateTo(enemyController.EnemyStates.EnemyWalk);
        }

    }

    public override void OnExit()
    {
        base.OnExit();
    }

    private void CheckWallOrGap()
    {
        if (enemyController.EnemyCollision.IsWallChecked() || !enemyController.EnemyCollision.IsGroundChecked())
        {
            enemyController.EnemyMovement.HandleOnlyFlip();
        }
    }
}
