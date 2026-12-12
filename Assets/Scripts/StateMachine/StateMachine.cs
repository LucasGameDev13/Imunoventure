using UnityEngine;

public class StateMachine 
{
    public StateController currentState;
    private bool switchOffStateMachine;


    public void InitializeState(StateController _currentState)
    {
        switchOffStateMachine = false;
        currentState = _currentState;
        currentState.OnEnter();
    }

    public void UpdateState()
    {
        currentState.OnUpdate();
    }

    public void FixedUpdateState()
    {
        currentState.OnFixedUpdate();
    }

    public void OnChangeState(StateController _newState)
    {
        if (switchOffStateMachine) { return; }
        currentState.OnExit();
        currentState = _newState;
        currentState.OnEnter();
    }

    public void StateTriggerCalled()
    {
        currentState.StateTriggerCalled();
    }

    public void SwitchStateMachineOff()
    {
        switchOffStateMachine = true;
    }

    public void SwitchStateMachineOn()
    {
        switchOffStateMachine = false;
    }
}
