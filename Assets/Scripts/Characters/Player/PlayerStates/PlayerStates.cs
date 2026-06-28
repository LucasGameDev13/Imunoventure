using UnityEngine;

public class PlayerStates : StateController
{
    protected PlayerController playerController;

    public PlayerStates(StateMachine _stateMachine, string _animBoolName, PlayerController _playerController) : base(_stateMachine, _animBoolName)
    {
        playerController = _playerController;
        anim = playerController.PlayerAnim.Anim;
        rb = playerController.PlayerMovement.Rb;
    }

    public override void OnEnter()
    {
        base.OnEnter();
    }

   
    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
        //anim.SetFloat("yVelocity", rb.linearVelocity.y);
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
