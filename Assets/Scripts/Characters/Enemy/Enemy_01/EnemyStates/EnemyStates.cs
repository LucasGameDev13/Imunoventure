using UnityEngine;

public class EnemyStates : StateController
{
    protected EnemyController enemyController;
    protected Transform player;

    public EnemyStates(StateMachine _stateMachine, string _animBoolName, EnemyController _enemyController) : base(_stateMachine, _animBoolName)
    {
        enemyController = _enemyController;
        anim = enemyController.EnemyAnim.Anim;
        rb = enemyController.EnemyMovement.Rb;

    }

    public override void OnEnter()
    {
        base.OnEnter();
    }


    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        player = enemyController.EnemyCombat.Player;
    }

    public override void OnExit()
    {
        base.OnExit();
    }
}
