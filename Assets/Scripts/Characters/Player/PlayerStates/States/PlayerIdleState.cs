using UnityEngine;

public class PlayerIdleState : PlayerGroundState
{
    public PlayerIdleState(StateMachine _stateMachine, string _animBoolName, PlayerController _playerController) : base(_stateMachine, _animBoolName, _playerController)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();
        playerController.PlayerMovement.SetPlayerMovement(Vector2.zero);
    }


    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if (playerController.PlayerInputs.GetPlayerInput().x != 0)
        {
            ChangeStateTo(playerController.PlayerStates.PlayerWalk);
        }
    }

    public override void OnExit()
    {
        base.OnExit();
    }

}
