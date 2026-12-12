using UnityEngine;

public class FlyingEnemyStates : StateController
{
    protected FlyingEnemyController flyingEnemyController;
    protected Transform player;

    public FlyingEnemyStates(StateMachine _stateMachine, string _animBoolName, FlyingEnemyController _flyingEnemyController) : base(_stateMachine, _animBoolName)
    {
        flyingEnemyController = _flyingEnemyController;
        anim = flyingEnemyController.FlyingAnim.Anim;
        rb = flyingEnemyController.FlyingMovement.Rb;
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        player = flyingEnemyController.FlyingCombat.Player;
    }
}
