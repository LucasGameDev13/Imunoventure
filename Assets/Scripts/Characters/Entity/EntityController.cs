using UnityEngine;

public class EntityController : MonoBehaviour
{
    protected EntityMovementController entityMovementController;
    
    protected EntityCombatController entityCombatController;
    
    protected EntityHealthController entityHealthController;
    
    protected EntityStatesController entityStatesController;
    
    protected EntityAnimationController entityAnimationController;
    
    protected EntityCollisionController entityCollisionController;
    
    protected EntityVFXController entityVFXController;
    
    protected EntityAudioController entityAudioController;


    #region Properties

    public EntityMovementController EntityMovement { get { return entityMovementController; } }
    public EntityCombatController EntityCombat { get { return entityCombatController; } }
    public EntityHealthController EntityHealth { get { return entityHealthController; } }
    public EntityStatesController EntityStates { get { return entityStatesController; } }
    public EntityAnimationController EntityAnimation { get { return entityAnimationController; } }
    public EntityCollisionController EntityCollision { get { return entityCollisionController; } }
    public EntityVFXController EntityVFX { get { return entityVFXController; } }
    public EntityAudioController EntityAudio { get { return entityAudioController; } }

    #endregion


    protected virtual void Awake()
    {
        entityMovementController = GetComponent<EntityMovementController>();

        entityCombatController = GetComponent<EntityCombatController>();

        entityHealthController = GetComponent<EntityHealthController>();

        entityStatesController = GetComponent<EntityStatesController>();

        entityAnimationController = GetComponentInChildren<EntityAnimationController>();

        entityCollisionController = GetComponent<EntityCollisionController>();

        entityVFXController = GetComponent<EntityVFXController>();

        entityAudioController = GetComponent<EntityAudioController>();

    }


    protected virtual void Update()
    {
        if (GameManagerController.Instance == null) { return; }

        if (GameManagerController.Instance.GameLogicControl.IsGamePaused())
        {
            entityStatesController.stateMachine.SwitchStateMachineOff();
        }
        else
        {
            entityStatesController.stateMachine.SwitchStateMachineOn();
        }
    }
}
