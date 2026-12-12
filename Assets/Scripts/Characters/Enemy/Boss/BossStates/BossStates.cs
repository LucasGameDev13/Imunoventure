using UnityEngine;

public class BossStates : StateController
{
    protected BossController bossController;
    protected Transform player;

    public BossStates(StateMachine _stateMachine, string _animBoolName, BossController _bossController) : base(_stateMachine, _animBoolName)
    {
        bossController = _bossController;
        anim = bossController.BossAnim.Anim;
        rb = bossController.BossMovement.Rb;
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        player = bossController.BossCombat.Player;
    }

    protected bool HandlePlayerGone()
    {
        if (bossController.BossCombat.IsPlayerAlive) return false;

        ChangeStateTo(bossController.BossStates.Idle);

        return true;
    }
}