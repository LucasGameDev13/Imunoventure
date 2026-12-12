public class BossBiteState : BossStates
{
    public BossBiteState(StateMachine _stateMachine, string _animBoolName, BossController _bossController) : base(_stateMachine, _animBoolName, _bossController) { }

    public override void OnEnter()
    {
        base.OnEnter();
        bossController.BossMovement.StopMovement();
        bossController.BossAudio.PlayBossBiteAudio();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if (HandlePlayerGone()) return;

        // O dano sai pelo Animation Event StateTriggerBiteCalled.
        // O evento do último frame (StateTriggerCalled) encerra a mordida.
        if (triggerCalled)
        {
            ChangeStateTo(bossController.BossStates.Return);
        }
    }
}