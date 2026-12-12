using UnityEngine;

public class PlayerIdleWinState : PlayerStates
{
    public PlayerIdleWinState(StateMachine _stateMachine, string _animBoolName, PlayerController _playerController) : base(_stateMachine, _animBoolName, _playerController)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();
        playerController.PlayerStates.stateMachine.SwitchStateMachineOff();
        playerController.PlayerHealth.IsInvincible = true;
        playerController.PlayerInputs.InputActivation = false;
    }

    public override void OnExit()
    {
        base.OnExit();
    }

    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
        playerController.PlayerMovement.SetMovement(Vector2.zero);
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
    }
}
