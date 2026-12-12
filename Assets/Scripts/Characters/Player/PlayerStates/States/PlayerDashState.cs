using UnityEngine;

public class PlayerDashState : PlayerStates
{
    public PlayerDashState(StateMachine stateMachine, string animationName, PlayerController playerController) : base(stateMachine, animationName, playerController)
    {

    }

    public override void OnEnter()
    {
        base.OnEnter();

        playerController.PlayerMovement.ApplyDash();
        playerController.PlayerAudio.PlayPlayerDashAudio();
        playerController.PlayerMovement.SetDashInvincibility(true);
    }

    public override void OnExit()
    {
        playerController.PlayerMovement.SetDashInvincibility(false);

        base.OnExit();
    }

    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if (!playerController.PlayerMovement.IsDashing)
        {
            ChangeStateTo(playerController.PlayerStates.PlayerIdle);
            return;
        }
    }
}
