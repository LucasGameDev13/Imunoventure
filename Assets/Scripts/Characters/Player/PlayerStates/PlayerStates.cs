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
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if (IsDead())
        {
            return;
        }

        if (CanDash())
        {
            ChangeStateTo(playerController.PlayerStates.PlayerDash);
            return;
        }

        
    }

    public override void OnExit()
    {
        base.OnExit();
    }

    protected bool CanWalk()
    {
        float inputX = playerController.PlayerInputs.GetPlayerInput().x;
        bool isWall = playerController.PlayerCollision.IsWallChecked();
        int facing = playerController.PlayerMovement.FacingDir;

        if (inputX == 0 || (isWall && (inputX == facing)))
        {
            return false;
        }
        return true;
    }

    protected bool CanJump()
    {
        if (playerController.PlayerInputs.GetPlayerJumpInput() && playerController.PlayerCollision.IsGroundChecked())
        {
            return true;
        }

        return false;
    }

    protected bool CanDash()
    {
        if(playerController.PlayerInputs.GetPlayerDashInput() && playerController.PlayerMovement.CanDash)
        {
            return true;
        }

        return false;
    }

    protected bool CanAttack()
    {
        if(playerController.PlayerInputs.GetPlayerAttackInput() && 
           playerController.PlayerCollision.IsGroundChecked() && 
          !playerController.PlayerCombat.IsAttackOnCooldown)
        {
            return true;
        }

        return false;
    }

    protected bool IsDead()
    {
        if(playerController.PlayerHealth.IsDead)
        {
            return true;
        }
        return false;
    }
}
