using UnityEngine;

public class BossSpitState : BossStates
{

    public BossSpitState(StateMachine _stateMachine, string _animBoolName, BossController _bossController) : base(_stateMachine, _animBoolName, _bossController) { }

    public override void OnEnter()
    {
        base.OnEnter();

        bossController.BossAudio.PlayBossSplitAudio();
    }

    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();

        bossController.BossMovement.FollowPath();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if (HandlePlayerGone()) return;

        bossController.BossMovement.FaceTarget(player.position);


        if (triggerCalled)
        {
            ChangeStateTo(bossController.BossStates.Float);
        }
    }
}