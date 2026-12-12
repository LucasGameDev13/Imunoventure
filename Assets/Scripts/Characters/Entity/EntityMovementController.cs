using System.Collections;
using UnityEngine;

public class EntityMovementController : MonoBehaviour
{
    protected EntityController entityController;
    protected Rigidbody2D rb;

    [Header("Movement Settings")]
    [SerializeField] protected float movementSpeed;
    [SerializeField][Range(0, 1)] protected float movementSpeedMultiplier = 1;

    [Header("Attack Settings")]
    [SerializeField] protected Vector2[] attackMovement;

    [Header("Knockback Settings")]
    [SerializeField] protected Vector2 knockBackForce;
    [SerializeField] protected float knockBackDuration;
    [SerializeField] protected float knockBackCoolDown;
    protected bool isKnockingBack;
    protected bool canKnockBack = true;
    protected Coroutine knockBackCo;

    protected int facingDir = 1;

    protected bool facingRight = true;

    #region Properties
    public Rigidbody2D Rb { get { return rb; } }
    public int FacingDir { get { return facingDir; } }

    public bool FacingRight { get { return facingRight; } }
    public float MovementSpeedMultiplier { get { return movementSpeedMultiplier; } set { movementSpeedMultiplier = value; } }
    public float MovementSpeedMultiplierDefault { get; private set; }
    public bool IsKnockingBack { get { return isKnockingBack; } }
    #endregion

    protected virtual void Awake()
    {
        entityController = GetComponent<EntityController>();
        rb = GetComponent<Rigidbody2D>();
    }

    protected virtual void Start()
    {
        MovementSpeedMultiplierDefault = movementSpeedMultiplier;
    }

    public virtual void SetMovement(float _moveSpeedMultiplier = 1) { }
    public virtual void SetMovement(Vector2 _moveInput, float _moveSpeedMultiplier = 1) { }

    public virtual void ApplyKnockBack(float _direction)
    {
        if (isKnockingBack || !canKnockBack) { return; }

        if (knockBackCo != null)
        {
            StopCoroutine(knockBackCo);
        }

        knockBackCo = StartCoroutine(SetKnockBack(_direction));
    }

    protected IEnumerator SetKnockBack(float _direction)
    {
        canKnockBack = false;

        isKnockingBack = true;

        FaceAttackSource(_direction);

        entityController.EntityVFX.PlayHitVFX(knockBackDuration + knockBackCoolDown);

        rb.linearVelocity = Vector2.zero;

        rb.AddForce(new Vector2(knockBackForce.x * _direction, knockBackForce.y), ForceMode2D.Impulse);

        yield return new WaitForSeconds(knockBackDuration);

        isKnockingBack = false;

        rb.linearVelocity = Vector2.zero;

        yield return new WaitForSeconds(knockBackCoolDown);

        canKnockBack = true;
    }

    private void FaceAttackSource(float _direction)
    {
        int attackerDir = _direction > 0 ? -1 : 1;

        if (attackerDir != facingDir)
        {
            Flip();
        }
    }

    protected virtual void HandleFlip(float _movementHorizontal)
    {
        if (_movementHorizontal > 0 && !facingRight)
        {
            Flip();
        }
        else if (_movementHorizontal < 0 && facingRight)
        {
            Flip();
        }
    }

    public virtual void HandleOnlyFlip()
    {
        Flip();
    }

    private void Flip()
    {
        facingDir *= -1;
        facingRight = !facingRight;
        transform.Rotate(0, 180, 0);
    }
}
