public class BossReturnState : BossStates
{
    private int targetNode;
    private bool arrived;

    public BossReturnState(StateMachine _stateMachine, string _animBoolName, BossController _bossController) : base(_stateMachine, _animBoolName, _bossController) { }

    public override void OnEnter()
    {
        base.OnEnter();

        arrived = false;
        targetNode = bossController.BossMovement.GetNearestWaypointAmong(bossController.BossCombat.SpecialNodes);
    }

    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();

        if (!arrived)
        {
            arrived = bossController.BossMovement.MoveToWaypoint(targetNode, bossController.BossCombat.ReturnSpeedMultiplier);
        }
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if (HandlePlayerGone()) return;

        bossController.BossMovement.FaceTarget(player.position);

        if (arrived)
        {
            ChangeStateTo(bossController.BossStates.Idle);
        }
    }
}