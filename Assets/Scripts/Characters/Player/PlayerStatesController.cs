using UnityEngine;

public class PlayerStatesController : MonoBehaviour
{
    private PlayerController playerController;
    public StateMachine stateMachine { get; private set; }
    public PlayerIdleState PlayerIdle { get; private set; }
    public PlayerWalkState PlayerWalk { get; private set; }
    public PlayerAttackState PlayerAttack { get; private set; }
    public PlayerDashState PlayerDash { get; private set; }
    public PlayerJumpState PlayerJump { get; private set; }
    public PlayerFallState PlayerFall { get; private set; }

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        stateMachine = new StateMachine();
    }

    private void Start()
    {
        PlayerIdle = new PlayerIdleState(stateMachine, "Idle", playerController);
        PlayerWalk = new PlayerWalkState(stateMachine, "Walk", playerController);
        PlayerAttack = new PlayerAttackState(stateMachine, "Attack", playerController);
        PlayerDash = new PlayerDashState(stateMachine, "Dash", playerController);
        PlayerJump = new PlayerJumpState(stateMachine, "Jump", playerController);
        PlayerFall = new PlayerFallState(stateMachine, "Jump", playerController);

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
