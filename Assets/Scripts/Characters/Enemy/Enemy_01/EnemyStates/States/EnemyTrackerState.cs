using UnityEngine;

public class EnemyTrackerState : EnemyStates
{
    public EnemyTrackerState(StateMachine _stateMachine, string _animBoolName, EnemyController _enemyController) : base(_stateMachine, _animBoolName, _enemyController)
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

        if (player != null)
        {
            float playerX = player.position.x;
            float enemyX = enemyController.transform.position.x;
            float diff = playerX - enemyX;

            if (Mathf.Abs(diff) < 0.2f) return;

            bool shouldFaceRight = diff > 0;

            if (shouldFaceRight != enemyController.EnemyMovement.FacingRight)
            {
                enemyController.EnemyMovement.HandleOnlyFlip();
            }
        }

    }

    public override void OnExit()
    {
        base.OnExit();
    }
}
