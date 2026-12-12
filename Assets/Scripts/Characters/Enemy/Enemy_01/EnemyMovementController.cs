using UnityEngine;

public class EnemyMovementController : EntityMovementController
{
    private EnemyController enemyController;

    protected override void Awake()
    {
        base.Awake();

        enemyController = GetComponent<EnemyController>();
    }

    public override void SetMovement(float _moveSpeedMultiplier = 1)
    {
        base.SetMovement(_moveSpeedMultiplier);
        if (isKnockingBack) return;
        Rb.linearVelocity = new Vector2(_moveSpeedMultiplier * movementSpeed * facingDir, Rb.linearVelocity.y);
    }
}
