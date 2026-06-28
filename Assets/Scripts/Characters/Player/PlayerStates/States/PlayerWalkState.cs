using UnityEngine;

public class PlayerWalkState : PlayerGroundState
{
    public PlayerWalkState(StateMachine _stateMachine, string _animBoolName, PlayerController _playerController) : base(_stateMachine, _animBoolName, _playerController)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();
    }


    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();


        if(playerController.PlayerInputs.GetPlayerInput().x == 0)
        {
            ChangeStateTo(playerController.PlayerStates.PlayerIdle);
            return;
        }

        playerController.PlayerMovement.SetPlayerMovement(playerController.PlayerInputs.GetPlayerInput());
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
