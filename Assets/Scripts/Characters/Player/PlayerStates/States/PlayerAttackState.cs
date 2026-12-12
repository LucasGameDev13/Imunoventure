using UnityEngine;

public class PlayerAttackState : PlayerStates
{
    private int attackIndex;

    public PlayerAttackState(StateMachine _stateMachine, string _animBoolName, PlayerController _playerController) : base(_stateMachine, _animBoolName, _playerController)
    {

    }

    public override void OnEnter()
    {
        base.OnEnter();

        attackIndex = playerController.PlayerCombat.GetAttackIndex();
        EnterAttack();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        
        if(triggerCalled)
        {
            ChangeStateTo(playerController.PlayerStates.PlayerIdle);
        }
    }

    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
    }

    public override void OnExit()
    {
        base.OnExit();

        playerController.PlayerCombat.SetIsAttacking(false);

        playerController.PlayerCombat.LastAttackTime = Time.time;
    }

    private void EnterAttack()
    {
        playerController.PlayerMovement.SetMovement(Vector2.zero);

        playerController.PlayerCombat.SetIsAttacking(true);

        anim.SetInteger("AttackCombo", attackIndex);

        playerController.PlayerMovement.SetPlayerAttackMoment(attackIndex);
    }
}
