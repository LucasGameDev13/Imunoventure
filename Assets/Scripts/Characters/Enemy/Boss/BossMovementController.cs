using UnityEngine;

public class BossMovementController : EntityMovementController
{
    [Header("Path Settings")]
    [SerializeField] private BossPathsController path;
    [SerializeField] private float waypointReachDistance = 0.15f;

    [Header("Boss Hit Feedback")]
    [SerializeField] private float hitFeedbackDuration = 0.2f;

    private int currentWaypointIndex = -1;

    // Usado no Float e no Spit: segue os waypoints em ordem, em loop.
    public void FollowPath(float speedMultiplier = 1f)
    {
        if (isKnockingBack || path == null) return;

        // Primeira chamada: começa pelo waypoint mais próximo.
        if (currentWaypointIndex < 0)
        {
            currentWaypointIndex = path.GetNearestIndex(transform.position);
        }

        Vector2 target = path.GetPoint(currentWaypointIndex);
        Vector2 toTarget = target - (Vector2)transform.position;

        float speed = movementSpeed * speedMultiplier;

        // Considera "chegou" também quando o passo do próximo FixedUpdate passaria do ponto.
        float reachDistance = Mathf.Max(waypointReachDistance, speed * Time.fixedDeltaTime);

        if (toTarget.magnitude <= reachDistance)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % path.Count;
            target = path.GetPoint(currentWaypointIndex);
            toTarget = target - (Vector2)transform.position;
        }

        Vector2 direction = toTarget.normalized;
        Rb.linearVelocity = direction * speed;
    }

    // Usado no Dash: avanço direto numa direção fixa, com velocidade própria.
    public void DashTowards(Vector2 direction, float dashSpeed)
    {
        if (isKnockingBack) return;
        Rb.linearVelocity = direction.normalized * dashSpeed;
    }

    public void StopMovement()
    {
        if (isKnockingBack) return;
        Rb.linearVelocity = Vector2.zero;
    }

    public override void ApplyKnockBack(float _direction)
    {
        entityController.EntityVFX.PlayHitVFX(hitFeedbackDuration);
    }

    // O boss está perto deste waypoint? (usado pelo Float para sortear especiais nos nós)
    public bool IsNearWaypoint(int index, float tolerance = 0.4f)
    {
        if (path == null || index < 0 || index >= path.Count) return false;

        return Vector2.Distance(transform.position, path.GetPoint(index)) <= tolerance;
    }

    // Usado no Return: voa em linha reta até um waypoint. Retorna true quando chegou.
    public bool MoveToWaypoint(int index, float speedMultiplier = 1f)
    {
        if (path == null) return true;

        Vector2 toTarget = path.GetPoint(index) - (Vector2)transform.position;
        float speed = movementSpeed * speedMultiplier;

        if (toTarget.magnitude <= Mathf.Max(waypointReachDistance, speed * Time.fixedDeltaTime))
        {
            Rb.linearVelocity = Vector2.zero;
            currentWaypointIndex = index; // o Float retoma o circuito a partir daqui
            return true;
        }

        Rb.linearVelocity = toTarget.normalized * speed;
        return false;
    }

    // Entre uma lista de waypoints, devolve o mais próximo do boss.
    public int GetNearestWaypointAmong(int[] indices)
    {
        int best = indices[0];
        float bestDistance = float.MaxValue;

        foreach (int index in indices)
        {
            float distance = Vector2.Distance(transform.position, path.GetPoint(index));

            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = index;
            }
        }

        return best;
    }

    public void FaceTarget(Vector2 targetPosition)
    {
        float diff = targetPosition.x - transform.position.x;

        if (Mathf.Abs(diff) < 0.1f) return;

        bool shouldFaceRight = diff > 0;

        if (shouldFaceRight != facingRight)
        {
            HandleOnlyFlip();
        }
    }

    public bool MoveToPosition(Vector2 target, float speedMultiplier = 1f)
    {
        Vector2 toTarget = target - (Vector2)transform.position;
        float speed = movementSpeed * speedMultiplier;

        if (toTarget.magnitude <= Mathf.Max(waypointReachDistance, speed * Time.fixedDeltaTime))
        {
            Rb.linearVelocity = Vector2.zero;
            Rb.position = target; // encaixa exatamente no centro
            return true;
        }

        Rb.linearVelocity = toTarget.normalized * speed;
        return false;
    }
}