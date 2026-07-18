using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private PlayerInputsController playerInputsController;

    private PlayerMovementController playerMovementController;

    private PlayerCombatController playerCombatController;

    private PlayerHealthController playerHealthController;

    private PlayerStatesController playerStatesController;

    private PlayerAnimationController playerAnimatorController;

    private PlayerCollisionController playerCollisionController;

    private PlayerVFXController playerVFXController;

    private PlayerHUDController playerHUDController;

    #region Properties
    public PlayerInputsController PlayerInputs { get { return playerInputsController; } }
    public PlayerMovementController PlayerMovement { get { return  playerMovementController; } }
    public PlayerCombatController PlayerCombat { get { return playerCombatController; } }
    public PlayerHealthController PlayerHealth { get { return playerHealthController; } }
    public PlayerStatesController PlayerStates { get { return playerStatesController; } }
    public PlayerAnimationController PlayerAnim { get { return playerAnimatorController; } }
    public PlayerCollisionController PlayerCollision { get {  return playerCollisionController; } }
    public PlayerVFXController PlayerVFX { get { return playerVFXController; } }
    public PlayerHUDController PlayerHUD { get { return playerHUDController; } }
    #endregion

    private void Awake()
    {
        playerInputsController = GetComponent<PlayerInputsController>();

        playerMovementController = GetComponent<PlayerMovementController>();

        playerCombatController = GetComponent<PlayerCombatController>();

        playerHealthController = GetComponent<PlayerHealthController>();

        playerStatesController = GetComponent<PlayerStatesController>();

        playerAnimatorController = GetComponentInChildren<PlayerAnimationController>();

        playerCollisionController = GetComponent<PlayerCollisionController>();

        playerVFXController = GetComponent<PlayerVFXController>();

        playerHUDController = GetComponentInChildren<PlayerHUDController>();
    }

}
