using UnityEngine;

public class PlayerGroundState : PlayerStates
{
    public PlayerGroundState(StateMachine _stateMachine, string _animBoolName, PlayerController _playerController) : base(_stateMachine, _animBoolName, _playerController)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();
    }


    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();

        
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if(!playerController.PlayerCollision.IsGroundChecked())
        {
            ChangeStateTo(playerController.PlayerStates.PlayerFall);
            return;
        }

        if (playerController.PlayerInputs.GetPlayerJumpInput() && playerController.PlayerCollision.IsGroundChecked())
        {
            ChangeStateTo(playerController.PlayerStates.PlayerJump);
        }
    }

    public override void OnExit()
    {
        base.OnExit();
    }

    
}
