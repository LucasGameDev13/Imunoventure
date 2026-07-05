using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private PlayerInputsController playerInputsController;
    private PlayerMovementController playerMovementController;
    private PlayerStatesController playerStatesController;
    private PlayerAnimationController playerAnimatorController;
    private PlayerCollisionController playerCollisionController;

    public PlayerInputsController PlayerInputs { get { return playerInputsController; } }
    public PlayerMovementController PlayerMovement { get { return  playerMovementController; } }
    public PlayerStatesController PlayerStates { get { return playerStatesController; } }
    public PlayerAnimationController PlayerAnim { get { return playerAnimatorController; } }
    public PlayerCollisionController playerCollision { get {  return playerCollisionController; } }

    private void Awake()
    {

        playerInputsController = GetComponent<PlayerInputsController>();
        playerMovementController = GetComponent<PlayerMovementController>();
        playerStatesController = GetComponent<PlayerStatesController>();
        playerAnimatorController = GetComponentInChildren<PlayerAnimationController>();
        playerCollisionController = GetComponent<PlayerCollisionController>();
    }

}
