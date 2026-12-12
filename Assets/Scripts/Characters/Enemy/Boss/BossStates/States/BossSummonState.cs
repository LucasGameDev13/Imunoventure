using Unity.VisualScripting;

public class BossSummonState : BossStates
{
    public BossSummonState(StateMachine _stateMachine, string _animBoolName, BossController _bossController) : base(_stateMachine, _animBoolName, _bossController) { }

    public override void OnEnter()
    {
        base.OnEnter();

        bossController.BossMovement.StopMovement();

        bossController.BossAudio.PlayBossSummonAudio();

    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if (HandlePlayerGone()) return;

        // A invocação acontece via Animation Event (StateTriggerSummonCalled).
        if (triggerCalled)
        {
            ChangeStateTo(bossController.BossStates.Idle);
        }
    }

    public override void OnExit()
    {
        base.OnExit();

        bossController.BossAudio.StopBossSummonAudio();
    }
}