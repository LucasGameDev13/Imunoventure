using UnityEngine;

public class PlayerController : EntityController
{
    private PlayerInputsController playerInputsController;

    private PlayerMovementController playerMovementController;

    private PlayerCombatController playerCombatController;

    private PlayerHealthController playerHealthController;

    private PlayerStatesController playerStatesController;

    private PlayerAnimationController playerAnimatorController;

    private PlayerCollisionController playerCollisionController;

    private PlayerVFXController playerVFXController;

    private PlayerAudioController playerAudioController;

    private PlayerHUDController playerHUDController;
    private PlayerNPCTalkTrackerController playerNPCTalkTrackerController;

    #region Properties
    public PlayerInputsController PlayerInputs { get { return playerInputsController; } }
    public PlayerMovementController PlayerMovement { get { return playerMovementController; } }
    public PlayerCombatController PlayerCombat { get { return playerCombatController; } }
    public PlayerHealthController PlayerHealth { get { return playerHealthController; } }
    public PlayerStatesController PlayerStates { get { return playerStatesController; } }
    public PlayerAnimationController PlayerAnim { get { return playerAnimatorController; } }
    public PlayerCollisionController PlayerCollision { get { return playerCollisionController; } }
    public PlayerVFXController PlayerVFX { get { return playerVFXController; } }
    public PlayerAudioController PlayerAudio { get { return playerAudioController; } }
    public PlayerHUDController PlayerHUD { get { return playerHUDController; } }
    public PlayerNPCTalkTrackerController PlayerNPCTalkTrackerController { get { return playerNPCTalkTrackerController; } }
    #endregion


    protected override void Awake()
    {
        base.Awake();

        playerInputsController = GetComponent<PlayerInputsController>();

        playerMovementController = GetComponent<PlayerMovementController>();

        playerCombatController = GetComponent<PlayerCombatController>();

        playerHealthController = GetComponent<PlayerHealthController>();

        playerStatesController = GetComponent<PlayerStatesController>();

        playerAnimatorController = GetComponentInChildren<PlayerAnimationController>();

        playerCollisionController = GetComponent<PlayerCollisionController>();

        playerVFXController = GetComponent<PlayerVFXController>();

        playerAudioController = GetComponent<PlayerAudioController>();

        playerHUDController = GetComponentInChildren<PlayerHUDController>();
        playerNPCTalkTrackerController = GetComponentInChildren<PlayerNPCTalkTrackerController>();
    }

}
