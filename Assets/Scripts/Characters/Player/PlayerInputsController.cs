using UnityEngine;

public class PlayerInputsController : MonoBehaviour
{
    private GameInputsActions gameInputsAction;

    private Vector2 movementInput;
    private bool jumpInput;
    private bool dashInput;
    private bool attackInput;
    private bool powerupInput;

    private void Awake()
    {
        gameInputsAction = new GameInputsActions();
    }

    private void OnEnable()
    {
        gameInputsAction.Enable();   
    }

    private void OnDisable()
    {
        gameInputsAction.Disable();
    }

    private void Update()
    {
        movementInput = gameInputsAction.Player.Move.ReadValue<Vector2>();
    }

    public Vector2 GetPlayerInput()
    {
        return movementInput;
    }

    public bool GetPlayerJumpInput()
    {
        return jumpInput = gameInputsAction.Player.Jump.WasPerformedThisFrame();
    }

    public bool GetPlayerDashInput()
    {
        return dashInput = gameInputsAction.Player.Dash.WasPerformedThisFrame();
    }

    public bool GetPlayerAttackInput()
    {
        return attackInput = gameInputsAction.Player.Attack.WasPerformedThisFrame();
    }

    public bool GetPlayerPowerupInput()
    {
        return powerupInput = gameInputsAction.Player.Powerup.WasPerformedThisFrame();
    }
}
