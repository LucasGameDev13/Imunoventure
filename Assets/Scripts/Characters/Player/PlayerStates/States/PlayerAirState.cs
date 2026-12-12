using UnityEngine;

public class PlayerAirState : PlayerStates
{
    private float speedMultiplier;

    public PlayerAirState(StateMachine _stateMachine, string _animBoolName, PlayerController _playerController) : base(_stateMachine, _animBoolName, _playerController)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();
    }


    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();

        speedMultiplier = playerController.PlayerMovement.MovementSpeedMultiplier;

        playerController.PlayerMovement.SetMovement(playerController.PlayerInputs.GetPlayerInput(), speedMultiplier);
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
    }

    public override void OnExit()
    {
        base.OnExit();
    }
}
