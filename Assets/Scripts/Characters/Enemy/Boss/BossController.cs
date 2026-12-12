using UnityEngine;

public class BossController : EntityController
{
    protected BossMovementController bossMovementController;
    protected BossCombatController bossCombatController;
    protected BossCollisionController bossCollisionController;
    protected BossHealthController bossHealthController;
    protected BossAnimationController bossAnimationController;
    protected BossStatesController bossStatesController;
    protected EnemyVFXController enemyVFXController;
    protected BossAudioController bossAudioController;

    public BossMovementController BossMovement => bossMovementController;
    public BossCombatController BossCombat => bossCombatController;
    public BossCollisionController BossCollision => bossCollisionController;
    public BossHealthController BossHealth => bossHealthController;
    public BossAnimationController BossAnim => bossAnimationController;
    public BossStatesController BossStates => bossStatesController;
    public EnemyVFXController EnemyVFX => enemyVFXController;
    public BossAudioController BossAudio => bossAudioController;

    protected override void Awake()
    {
        base.Awake();

        bossMovementController = GetComponent<BossMovementController>();
        bossCombatController = GetComponent<BossCombatController>();
        bossCollisionController = GetComponent<BossCollisionController>();
        bossHealthController = GetComponent<BossHealthController>();
        bossAnimationController = GetComponentInChildren<BossAnimationController>();
        bossStatesController = GetComponent<BossStatesController>();
        enemyVFXController = GetComponent<EnemyVFXController>();
        bossAudioController = GetComponent<BossAudioController>();
    }

    protected override void Update()
    {
        if (!bossCombatController.IsPlayerAlive) return;

        base.Update();
    }
}