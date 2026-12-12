using UnityEngine;

public class BossStatesController : EntityStatesController
{
    private BossController bossController;

    public BossIdleState Idle { get; private set; }
    public BossFloatState Float { get; private set; }
    public BossSpitState Spit { get; private set; }
    public BossDashState Dash { get; private set; }
    public BossBiteState Bite { get; private set; }
    public BossReturnState Return { get; private set; }
    public BossSummonState Summon { get; private set; }
    public BossDeathState Death { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        bossController = GetComponent<BossController>();
    }

    protected override void Start()
    {
        Idle = new BossIdleState(stateMachine, "Idle", bossController);
        Float = new BossFloatState(stateMachine, "Float", bossController);
        Spit = new BossSpitState(stateMachine, "Spit", bossController);
        Dash = new BossDashState(stateMachine, "Dash", bossController);
        Bite = new BossBiteState(stateMachine, "Bite", bossController);
        Return = new BossReturnState(stateMachine, "Float", bossController);
        Summon = new BossSummonState(stateMachine, "Summon", bossController);
        Death = new BossDeathState(stateMachine, "Death", bossController);

        stateMachine.InitializeState(Idle);
    }
}