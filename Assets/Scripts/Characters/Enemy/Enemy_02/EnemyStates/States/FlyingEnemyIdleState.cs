using UnityEngine;

public class FlyingEnemyIdleState : FlyingEnemyStates
{
    private float attackCooldownCounter;

    public FlyingEnemyIdleState(StateMachine _stateMachine, string _animBoolName, FlyingEnemyController _flyingEnemyController) : base(_stateMachine, _animBoolName, _flyingEnemyController) { }

    public override void OnEnter()
    {
        base.OnEnter();
        attackCooldownCounter = flyingEnemyController.FlyingCombat.AttackCooldown;
    }

    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
        flyingEnemyController.FlyingMovement.Float();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if (player == null) return;

        flyingEnemyController.FlyingMovement.FaceTarget(player.position);

        attackCooldownCounter -= Time.deltaTime;

        if (attackCooldownCounter <= 0)
        {
            ChangeStateTo(flyingEnemyController.FlyingStates.Attack);
        }
    }
}
