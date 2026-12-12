using System;
using UnityEngine;

public class BossHealthController : EntityHealthController
{
    public event Action<float> OnHealthChanged;

    private BossController bossController;

    protected override void Awake()
    {
        base.Awake();
        bossController = GetComponent<BossController>();
    }

    public override void TakeDamage(float amount)
    {
        if (isDead) return;

        base.TakeDamage(amount);

        float healthNormalized = currentHealth / maxHealth;

        OnHealthChanged?.Invoke(healthNormalized);
        bossController.BossAudio.PlayBossHitAudio();
        bossController.BossCombat.CheckPhaseTransition(healthNormalized);
    }

    protected override void Die()
    {
        base.Die();

        GameManagerController.Instance?.GameLogicControl.OnGameOverWin?.Invoke();

        bossController.BossCombat.PlayerController?.PlayerStates.stateMachine.OnChangeState(
            bossController.BossCombat.PlayerController?.PlayerStates.PlayerIdleWin);

        bossController.BossStates.stateMachine.OnChangeState(bossController.BossStates.Death);

    }
}