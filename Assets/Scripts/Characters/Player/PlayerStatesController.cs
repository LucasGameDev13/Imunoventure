using UnityEngine;

public class PlayerStatesController : EntityStatesController
{
    private PlayerController playerController;
    public PlayerIdleState PlayerIdle { get; private set; }
    public PlayerWalkState PlayerWalk { get; private set; }
    public PlayerAttackState PlayerAttack { get; private set; }
    public PlayerDashState PlayerDash { get; private set; }
    public PlayerJumpState PlayerJump { get; private set; }
    public PlayerFallState PlayerFall { get; private set; }
    public PlayerDeadState PlayerDead { get; private set; }
    public PlayerIdleWinState PlayerIdleWin { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        playerController = GetComponent<PlayerController>();
    }

    protected override void Start()
    {
        PlayerIdle = new PlayerIdleState(stateMachine, "Idle", playerController);
        PlayerWalk = new PlayerWalkState(stateMachine, "Walk", playerController);
        PlayerAttack = new PlayerAttackState(stateMachine, "Attack", playerController);
        PlayerDash = new PlayerDashState(stateMachine, "Dash", playerController);
        PlayerJump = new PlayerJumpState(stateMachine, "Jump", playerController);
        PlayerFall = new PlayerFallState(stateMachine, "Jump", playerController);
        PlayerDead = new PlayerDeadState(stateMachine, "Dead", playerController);
        PlayerIdleWin = new PlayerIdleWinState(stateMachine, "IdleWin", playerController);

        stateMachine.InitializeState(PlayerIdle);
    }
}
