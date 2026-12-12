using UnityEngine;

public class BossFloatState : BossStates
{
    private float spitTimer;
    private int lastNodeRolled = -1;

    public BossFloatState(StateMachine _stateMachine, string _animBoolName, BossController _bossController) : base(_stateMachine, _animBoolName, _bossController) { }

    public override void OnEnter()
    {
        base.OnEnter();

        spitTimer = bossController.BossCombat.SpitCooldown * bossController.BossCombat.CooldownMultiplier;
    }

    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
        bossController.BossMovement.FollowPath();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if (HandlePlayerGone()) return;

        bossController.BossMovement.FaceTarget(player.position);

        bossController.BossCombat.TickSpecialCooldown(Time.deltaTime);

        if (RollSpecialAtNode()) return;

        spitTimer -= Time.deltaTime;

        if (spitTimer <= 0)
        {
            ChangeStateTo(bossController.BossStates.Spit);
        }
    }

    // Sorteia um especial uma única vez a cada passagem por um nó especial.
    private bool RollSpecialAtNode()
    {
        int node = GetNearbyNode();

        if (node < 0)
        {
            lastNodeRolled = -1;
            return false;
        }

        if (node == lastNodeRolled) return false;

        lastNodeRolled = node;

        if (!bossController.BossCombat.TryRollSpecial(out BossSpecial special)) return false;

        ChangeStateTo(special == BossSpecial.Dash
            ? bossController.BossStates.Dash
            : bossController.BossStates.Summon);

        return true;
    }

    private int GetNearbyNode()
    {
        foreach (int node in bossController.BossCombat.SpecialNodes)
        {
            if (bossController.BossMovement.IsNearWaypoint(node)) return node;
        }

        return -1;
    }
}