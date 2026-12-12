using UnityEngine;

public class FlyingEnemyController : EntityController
{
    protected FlyingEnemyMovementController flyingMovementController;
    protected FlyingEnemyCombatController flyingCombatController;
    protected FlyingEnemyCollisionController flyingCollisionController;
    protected FlyingEnemyStatesController flyingStatesController;
    protected FlyingEnemyAnimationController flyingAnimationController;
    protected FlyingEnemyHealthController flyingHealthController;
    protected EnemyVFXController enemyVFXController;
    protected EnemyAudioController enemyAudioController;

    public FlyingEnemyMovementController FlyingMovement => flyingMovementController;
    public FlyingEnemyCombatController FlyingCombat => flyingCombatController;
    public FlyingEnemyCollisionController FlyingCollision => flyingCollisionController;
    public FlyingEnemyStatesController FlyingStates => flyingStatesController;
    public FlyingEnemyAnimationController FlyingAnim => flyingAnimationController;
    public FlyingEnemyHealthController FlyingHealth => flyingHealthController;
    public EnemyVFXController EnemyVFX => enemyVFXController;
    public EnemyAudioController EnemyAudio => enemyAudioController;

    protected override void Awake()
    {
        base.Awake();

        flyingMovementController = GetComponent<FlyingEnemyMovementController>();
        flyingCombatController = GetComponent<FlyingEnemyCombatController>();
        flyingCollisionController = GetComponent<FlyingEnemyCollisionController>();
        flyingStatesController = GetComponent<FlyingEnemyStatesController>();
        flyingAnimationController = GetComponentInChildren<FlyingEnemyAnimationController>();
        flyingHealthController = GetComponent<FlyingEnemyHealthController>();
        enemyVFXController = GetComponent<EnemyVFXController>();
        enemyAudioController = GetComponent<EnemyAudioController>();
    }

    protected override void Update()
    {
        base.Update();
        flyingCombatController.UpdatePlayerTracking(flyingCollisionController);
    }
}
