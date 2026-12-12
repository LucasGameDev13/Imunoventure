using UnityEngine;

public class BossDeathState : BossStates
{
    private const float SpeedMultiplier = 1.5f;

    private Vector2 screenCenter;
    private bool finished;

    public BossDeathState(StateMachine _stateMachine, string _animBoolName, BossController _bossController) : base(_stateMachine, _animBoolName, _bossController) 
    {
    
    }

    public override void OnEnter()
    {
        base.OnEnter();

        finished = false;

        GameManagerController.Instance.AudioControl.StopCurrentBGMusic();

        screenCenter = GetScreenCenter();

        bossController.BossMovement.StopMovement();
    }

    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();

        if (finished) return;

        if (bossController.BossMovement.MoveToPosition(screenCenter, SpeedMultiplier))
        {
            FinishDeath();
        }
    }

    private void FinishDeath()
    {
        finished = true;

        GameManagerController.Instance?.PlayCutScene(bossController.transform);

        Object.Destroy(bossController.gameObject);
    }

    private Vector2 GetScreenCenter()
    {
        Camera cam = Camera.main;

        if (cam == null) return bossController.transform.position;

        return cam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0f));
    }
}
