using UnityEngine;

public class FlyingEnemyMovementController : EntityMovementController
{
    [Header("Floating Settings")]
    [SerializeField] private float floatAmplitude = 0.3f;
    [SerializeField] private float floatSpeed = 2f;

    private Vector2 originPosition;
    private bool originSet;

    public void Float()
    {
        if (isKnockingBack) return;

        if (!originSet)
        {
            originPosition = transform.position;
            originSet = true;
        }

        float newY = originPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        Rb.MovePosition(new Vector2(originPosition.x, newY));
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
}
