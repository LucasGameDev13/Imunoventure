using UnityEngine;

public class FlyingEnemyHealthController : EntityHealthController
{
    private FlyingEnemyController flyingEnemyController;

    protected override void Awake()
    {
        base.Awake();
        flyingEnemyController = GetComponent<FlyingEnemyController>();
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

        flyingEnemyController.EnemyVFX.PlayDeathVFX(transform.position);

        GameManagerController.Instance?.AudioControl.PlayEnemyDeathAudio();

        Destroy(gameObject);
    }
}
