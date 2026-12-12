using UnityEngine;

public class PlayerDeadState : PlayerStates
{
    public PlayerDeadState(StateMachine _stateMachine, string _animBoolName, PlayerController _playerController) : base(_stateMachine, _animBoolName, _playerController)
    {

    }

    public override void OnEnter()
    {
        base.OnEnter();
        playerController.PlayerVFX.PlayDeathVFX();
    }

    public override void OnExit()
    {
        base.OnExit();
    }

    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
    }
}
