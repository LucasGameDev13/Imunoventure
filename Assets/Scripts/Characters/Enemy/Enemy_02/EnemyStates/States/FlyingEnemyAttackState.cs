using UnityEngine;

public class FlyingEnemyAttackState : FlyingEnemyStates
{
    public FlyingEnemyAttackState(StateMachine _stateMachine, string _animBoolName, FlyingEnemyController _flyingEnemyController) : base(_stateMachine, _animBoolName, _flyingEnemyController) { }

    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
        flyingEnemyController.FlyingMovement.Float();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if (player != null)
        {
            flyingEnemyController.FlyingMovement.FaceTarget(player.position);
        }

        if (triggerCalled)
        {
            ChangeStateTo(flyingEnemyController.FlyingStates.Idle);
            return;
        }
    }
}
