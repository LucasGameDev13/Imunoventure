using UnityEngine;

public class FlyingEnemyStatesController : EntityStatesController
{
    private FlyingEnemyController flyingEnemyController;

    public FlyingEnemyIdleState Idle { get; private set; }

    public FlyingEnemyAttackState Attack { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        flyingEnemyController = GetComponent<FlyingEnemyController>();
    }

    protected override void Start()
    {
        Idle = new FlyingEnemyIdleState(stateMachine, "Idle", flyingEnemyController);
        Attack = new FlyingEnemyAttackState(stateMachine, "Attack", flyingEnemyController);

        stateMachine.InitializeState(Idle);
    }
}
