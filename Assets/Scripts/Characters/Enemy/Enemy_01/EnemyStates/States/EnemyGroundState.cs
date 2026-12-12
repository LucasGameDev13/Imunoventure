using UnityEngine;

public class EnemyGroundState : EnemyStates
{
    public EnemyGroundState(StateMachine _stateMachine, string _animBoolName, EnemyController _enemyController) : base(_stateMachine, _animBoolName, _enemyController)
    {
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


        if (player != null)
        {
            ChangeStateTo(enemyController.EnemyStates.EnemyChase);
        }
    }

    public override void OnExit()
    {
        base.OnExit();
    }
}
