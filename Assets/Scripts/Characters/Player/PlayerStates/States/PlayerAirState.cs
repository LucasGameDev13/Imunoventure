using UnityEngine;

public class PlayerAirState : PlayerStates
{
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

        float speedMultiplier = playerController.PlayerMovement.MovementSpeedMultiplier;

        playerController.PlayerMovement.SetPlayerMovement(playerController.PlayerInputs.GetPlayerInput(), speedMultiplier);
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
