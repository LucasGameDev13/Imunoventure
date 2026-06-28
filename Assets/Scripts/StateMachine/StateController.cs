using UnityEngine;

public class StateController
{
    protected StateMachine stateMachine;
    protected string animBoolName;

    protected Rigidbody2D rb;
    protected Animator anim;

    protected float stateTimer;
    protected bool triggerCalled;

    public StateController(StateMachine _stateMachine, string _animBoolName)
    {
        stateMachine = _stateMachine;
        animBoolName = _animBoolName;
    }

    public virtual void OnEnter()
    {
        triggerCalled = false;
        anim.SetBool(animBoolName, true);
    }

    public virtual void OnUpdate()
    {
        stateTimer -= Time.deltaTime;
    }

    public virtual void OnFixedUpdate()
    {

    }

    public virtual void OnExit()
    {
        anim.SetBool(animBoolName, false);
    }

    public void StateTriggerCalled()
    {
        triggerCalled = true;
    }

    protected virtual void ChangeStateTo(StateController _newState)
    { 
        stateMachine.OnChangeState(_newState);
    }
}
