using UnityEngine;

public class PlayerStatesController : MonoBehaviour
{
    private PlayerController playerController;
    public StateMachine stateMachine { get; private set; }
    public PlayerIdleState PlayerIdle { get; private set; }
    public PlayerWalkState PlayerWalk { get; private set; }

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        stateMachine = new StateMachine();
    }

    private void Start()
    {
        PlayerIdle = new PlayerIdleState(stateMachine, "Idle", playerController);
        PlayerWalk = new PlayerWalkState(stateMachine, "Walk", playerController);
        stateMachine.InitializeState(PlayerIdle);
    }

    private void Update()
    {
        stateMachine.UpdateState();
    }

    private void FixedUpdate()
    {
        stateMachine.FixedUpdateState();
    }
}
