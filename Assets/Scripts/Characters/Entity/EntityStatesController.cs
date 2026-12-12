using UnityEngine;

public class EntityStatesController : MonoBehaviour
{

    public StateMachine stateMachine { get; private set; }


    protected virtual void Awake()
    {
        stateMachine = new StateMachine();
    }

    protected virtual void Start()
    {

    }

    protected virtual void Update()
    {

        stateMachine.UpdateState();
    }

    protected virtual void FixedUpdate()
    {
        stateMachine.FixedUpdateState();
    }
}
