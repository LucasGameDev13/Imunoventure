using UnityEngine;

public class EnemyController : EntityController
{
    protected EnemyMovementController enemyMovementController;

    protected EnemyCombatController enemyCombatController;

    protected EnemyHealthController enemyHealthController;

    protected EnemyStatesController enemyStatesController;

    protected EnemyAnimationController enemyAnimationController;

    protected EnemyCollisionController enemyCollisionController;

    protected EnemyVFXController enemyVFXController;

    protected EnemyAudioController enemyAudioController;


    #region Properties

    public EnemyMovementController EnemyMovement { get { return enemyMovementController; } }
    public EnemyCombatController EnemyCombat { get { return enemyCombatController; } }
    public EnemyHealthController EnemyHealth { get { return enemyHealthController; } }
    public EnemyStatesController EnemyStates { get { return enemyStatesController; } }
    public EnemyAnimationController EnemyAnim { get { return enemyAnimationController; } }
    public EnemyCollisionController EnemyCollision { get { return enemyCollisionController; } }
    public EnemyVFXController EnemyVFX { get { return enemyVFXController; } }
    public EnemyAudioController EnemyAudio { get { return enemyAudioController; } }

    #endregion

    protected override void Awake()
    {
        base.Awake();

        enemyMovementController = GetComponent<EnemyMovementController>();

        enemyCombatController = GetComponent<EnemyCombatController>();

        enemyHealthController = GetComponent<EnemyHealthController>();

        enemyStatesController = GetComponent<EnemyStatesController>();

        enemyAnimationController = GetComponentInChildren<EnemyAnimationController>();

        enemyCollisionController = GetComponent<EnemyCollisionController>();

        enemyVFXController = GetComponent<EnemyVFXController>();

        enemyAudioController = GetComponent<EnemyAudioController>();
    }


    protected override void Update()
    {
        base.Update();
        enemyCombatController.UpdatePlayerTracking(enemyCollisionController);
    }
}
