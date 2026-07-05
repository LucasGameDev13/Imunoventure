using UnityEngine;

public class PlayerFallState : PlayerAirState
{
    public PlayerFallState(StateMachine _stateMachine, string _animBoolName, PlayerController _playerController) : base(_stateMachine, _animBoolName, _playerController)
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

        if(playerController.PlayerCollision.IsGroundChecked())
        {
            ChangeStateTo(playerController.PlayerStates.PlayerIdle);
            return;
        }
    }

    public override void OnExit()
    {
        base.OnExit();
    }
}
