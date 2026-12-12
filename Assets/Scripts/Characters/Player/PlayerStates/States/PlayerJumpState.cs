using UnityEngine;

public class PlayerJumpState : PlayerAirState
{
    public PlayerJumpState(StateMachine _stateMachine, string _animBoolName, PlayerController _playerController) : base(_stateMachine, _animBoolName, _playerController)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();
        playerController.PlayerMovement.SetPlayerJump();
        playerController.PlayerAudio.PlayPlayerJumpAudio();
    }


    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();

        if(rb.linearVelocity.y < 0)
        {
            ChangeStateTo(playerController.PlayerStates.PlayerFall);
            return;
        }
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
