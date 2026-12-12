using UnityEngine;

public class EnemyStatesController : EntityStatesController
{
    private EnemyController enemyController;
    public EnemyIdleState EnemyIdle { get; private set; }
    public EnemyWalkState EnemyWalk { get; private set; }
    public EnemyChaseState EnemyChase { get; private set; }
    public EnemyBattleState EnemyBattle { get; private set; }
    public EnemyAttackState EnemyAttack { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        enemyController = GetComponent<EnemyController>();
    }

    protected override void Start()
    {
        EnemyIdle = new EnemyIdleState(stateMachine, "Idle", enemyController);
        EnemyWalk = new EnemyWalkState(stateMachine, "Walk", enemyController);
        EnemyChase = new EnemyChaseState(stateMachine, "Walk", enemyController);
        EnemyBattle = new EnemyBattleState(stateMachine, "Idle", enemyController);
        EnemyAttack = new EnemyAttackState(stateMachine, "Attack", enemyController);
        stateMachine.InitializeState(EnemyIdle);
    }
}
