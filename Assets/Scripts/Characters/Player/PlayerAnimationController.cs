using UnityEngine;

public class PlayerAnimationController : EntityAnimationController
{
    private PlayerController playerController;


    protected override void Awake()
    {
        base.Awake();
        playerController = GetComponentInParent<PlayerController>();
    }

    //This method is called through the animation event.
    private void StateTriggerCalled()
    {    
        playerController.PlayerStates.stateMachine.StateTriggerCalled();
        
    }

    //This method is called through the animation event.
    private void StateTriggerDeadCalled()
    {
        playerController.PlayerStates.stateMachine.SwitchStateMachineOff();
        GameManagerController.Instance?.PlayGameOverLose();
    }

    private void StateTriggerAttackCalled()
    {
        playerController.PlayerCombat.ApplyDamage();
    }
}
