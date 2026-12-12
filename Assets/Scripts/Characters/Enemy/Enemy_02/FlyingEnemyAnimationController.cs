using UnityEngine;

public class FlyingEnemyAnimationController : EntityAnimationController
{
    private FlyingEnemyController flyingEnemyController;

    protected override void Awake()
    {
        base.Awake();
        flyingEnemyController = GetComponentInParent<FlyingEnemyController>();
    }

    // Chamado por Animation Event, nos frames de transição de estado
    private void StateTriggerCalled()
    {
        flyingEnemyController.FlyingStates.stateMachine.StateTriggerCalled();
    }

    // Chamado por Animation Event, no frame exato do "cuspe"
    private void StateTriggerAttackCalled()
    {
        flyingEnemyController.FlyingCombat.ApplyDamage();
    }
}
