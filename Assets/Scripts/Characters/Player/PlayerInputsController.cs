using UnityEngine;

public class PlayerInputsController : MonoBehaviour
{
    private GameInputsActions gameInputsAction;

    private Vector2 movementInput;
    private bool jumpInput;
    private bool dashInput;
    private bool attackInput;
    private bool powerupInput;
    private bool interactionInput;

    private bool inputActivation = true;

    public bool InputActivation { get { return inputActivation;  } set { inputActivation = value; } }

    private void Awake() => gameInputsAction = new GameInputsActions();
    private void OnEnable() => gameInputsAction.Enable();
    private void OnDisable() => gameInputsAction.Disable();

    private void Update()
    {
        movementInput = inputActivation ? gameInputsAction.Player.Move.ReadValue<Vector2>() : Vector2.zero;
    }

    public Vector2 GetPlayerInput() => inputActivation ? movementInput : Vector2.zero;

    public bool GetPlayerJumpInput() => inputActivation && gameInputsAction.Player.Jump.WasPerformedThisFrame();
    public bool GetPlayerDashInput() => inputActivation && gameInputsAction.Player.Dash.WasPerformedThisFrame();
    public bool GetPlayerAttackInput() => inputActivation && gameInputsAction.Player.Attack.WasPerformedThisFrame();
    public bool GetPlayerPowerupInput() => inputActivation && gameInputsAction.Player.Powerup.WasPerformedThisFrame();
    public bool GetPlayerInteractionInput() => gameInputsAction.Player.Interaction.WasPerformedThisFrame();
}
