using System;
using UnityEngine;

public class EnemyHealthController : EntityHealthController
{
    private EnemyController enemyController;

    protected override void Awake()
    {
        base.Awake();
        enemyController = GetComponentInParent<EnemyController>();

        
    }

    protected override void Start()
    {
        base.Start();

        if (GameManagerController.Instance?.GameLogicControl != null)
        {
            GameManagerController.Instance.GameLogicControl.OnGameOverWin += TriggerVictoryDeath;
        }
    }

    private void OnDestroy()
    {
        if (GameManagerController.Instance?.GameLogicControl != null)
        {
            GameManagerController.Instance.GameLogicControl.OnGameOverWin -= TriggerVictoryDeath;
        }
    }

    private void TriggerVictoryDeath()
    {
        FatalDamage();
    }

    protected override void Die()
    {
        base.Die();

        enemyController.EnemyVFX.PlayDeathVFX(transform.position);

        GameManagerController.Instance?.AudioControl.PlayEnemyDeathAudio();

        Destroy(gameObject);
    }
}
