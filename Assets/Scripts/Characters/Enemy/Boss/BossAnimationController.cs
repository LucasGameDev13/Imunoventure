using UnityEngine;

public class BossAnimationController : EntityAnimationController
{
    private BossController bossController;

    protected override void Awake()
    {
        base.Awake();
        bossController = GetComponentInParent<BossController>();
    }

    // Fim de uma animação de estado (dispara a transição no estado atual via triggerCalled).
    private void StateTriggerCalled()
    {
        bossController.BossStates.stateMachine.StateTriggerCalled();
    }

    // Frame exato da mordida (Dash).
    private void StateTriggerBiteCalled()
    {
        bossController.BossCombat.ApplyDamage();
    }

    // Frame exato do cuspe (Spit).
    private void StateTriggerSpitCalled()
    {
        bossController.BossCombat.SpawnSpitProjectile();
    }

    // Frame exato da invocação (Summon).
    private void StateTriggerSummonCalled()
    {
        bossController.BossCombat.SummonEnemies();
    }
}