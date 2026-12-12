using UnityEngine;

public class EnemyAnimationController : EntityAnimationController
{
    private EnemyController enemyController;


    protected override void Awake()
    {
        base.Awake();
        enemyController = GetComponentInParent<EnemyController>();
    }

    private void StateTriggerCalled()
    {
        enemyController.EnemyStates.stateMachine.StateTriggerCalled();

    }

    private void StateTriggerAttackCalled()
    {
        enemyController.EnemyCombat.ApplyDamage();
    }
}
