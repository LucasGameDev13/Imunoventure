using UnityEngine;

public class BossIdleState : BossStates
{
    private float idleTimer;

    public BossIdleState(StateMachine _stateMachine, string _animBoolName, BossController _bossController) : base(_stateMachine, _animBoolName, _bossController) { }

    public override void OnEnter()
    {
        base.OnEnter();

        idleTimer = bossController.BossCombat.RestDuration;

        bossController.BossMovement.StopMovement();
        bossController.BossCollision.SetContactDamage(false);
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if (!bossController.BossCombat.IsPlayerAlive)
        {
            bossController.BossMovement.StopMovement();
            bossController.BossStates.stateMachine.SwitchStateMachineOff();
            return;
        }

        idleTimer -= Time.deltaTime;

        if (idleTimer <= 0)
        {
            ChangeStateTo(bossController.BossStates.Float);
        }
    }

    public override void OnExit()
    {
        base.OnExit();

        bossController.BossCollision.SetContactDamage(true);
    }
}