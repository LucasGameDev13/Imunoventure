using UnityEngine;

public class BossDashState : BossStates
{
    private Vector2 dashDirection;
    private float dashTimer;

    public BossDashState(StateMachine _stateMachine, string _animBoolName, BossController _bossController) : base(_stateMachine, _animBoolName, _bossController) { }

    public override void OnEnter()
    {
        base.OnEnter();

        dashTimer = bossController.BossCombat.DashMaxDuration;

        Transform target = bossController.BossCombat.Player;

        if (target != null)
        {
            // Direção fixada no início: o player consegue desviar da investida.
            dashDirection = (target.position - bossController.transform.position).normalized;
            bossController.BossMovement.FaceTarget(target.position);
        }
    }

    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
        bossController.BossMovement.DashTowards(dashDirection, bossController.BossCombat.DashSpeed);
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if (HandlePlayerGone()) return;

        dashTimer -= Time.deltaTime;

        float distance = Vector2.Distance(bossController.transform.position, player.position);

        // Termina por tempo, ou antes, se já chegou perto o bastante para morder.
        if (dashTimer <= 0 || distance <= bossController.BossCombat.BiteRange)
        {
            ChangeStateTo(bossController.BossStates.Bite);
        }
    }
}