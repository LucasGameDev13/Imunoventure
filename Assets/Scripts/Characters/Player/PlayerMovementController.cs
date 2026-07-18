using System.Collections;
using UnityEngine;

public class PlayerMovementController : MonoBehaviour
{
    private PlayerController playerController;
    private Rigidbody2D rb;

    [Header("Movement Settings")]
    [SerializeField] private float movementSpeed;
    [SerializeField][Range(0,1)] private float movementSpeedMultiplier = 1;

    [Header("Attack Settings")]
    [SerializeField] private Vector2[] attackMovement;
    private bool isAttacking;

    [Header("Jump Settings")]
    [SerializeField] private float jumpForce;

    [Header("Dash Settings")]
    [SerializeField] private float dashForce;
    [SerializeField] private float dashDuration;
    [SerializeField] private float dashCoolDown;
    private bool isDashing;
    private bool isDashOnCoolDown;
    private Coroutine dashCo;

    [Header("Knockback Settings")]
    [SerializeField] private Vector2 knockBackForce;
    [SerializeField] private float knockBackDuration;
    [SerializeField] private float knockBackCoolDown;
    private bool isKnockingBack;
    private bool canKnockBack = true;
    private Coroutine knockBackCo;

    private int facingDir = 1;

    private bool facingRight = true;

    #region Properties
    public Rigidbody2D Rb { get { return  rb; } }
    public int FacingDir { get { return facingDir; } }
    public float MovementSpeedMultiplier { get { return movementSpeedMultiplier; } set { movementSpeedMultiplier = value; } }
    public bool IsDashing { get { return isDashing; } }
    public bool CanDash { get { return !isDashing && !isDashOnCoolDown; } }
    public bool IsKnockingBack { get { return isKnockingBack; } }
    #endregion

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetPlayerJump()
    {
        if (isDashing || isKnockingBack || isAttacking) { return; }
        rb.AddForce(new Vector2(rb.linearVelocity.x, jumpForce), ForceMode2D.Impulse);
    }

    public void SetPlayerMovement(Vector2 _movementInput, float _movementSpeedMultiplier = 1)
    {
        if(isDashing || isKnockingBack || isAttacking) { return; }
        rb.linearVelocity = new Vector2(_movementInput.x * movementSpeed * _movementSpeedMultiplier, rb.linearVelocity.y);
        HandleFlip(_movementInput.x);
    }

    public void SetPlayerAttackMoment(bool _isAttacking, int _attackIndex)
    {
        if (isDashing || isKnockingBack) { return; }
        isAttacking = _isAttacking;
        rb.linearVelocity = new Vector2(attackMovement[_attackIndex].x * movementSpeed, attackMovement[_attackIndex].y);
    }

    public void ApplyDash()
    {
        if (!CanDash) { return; }

        if (dashCo != null)
        {
            StopCoroutine(dashCo);
        }

        dashCo = StartCoroutine(SetDash());
    }
    
    private IEnumerator SetDash()
    {
        isDashing = true;

        isDashOnCoolDown = true;

        float originalGravityScale = rb.gravityScale;

        rb.gravityScale = 0f;

        rb.linearVelocity = new Vector2(facingDir * dashForce, 0);

        playerController.PlayerVFX.PlayDashTrail(dashDuration);

        yield return new WaitForSeconds(dashDuration);

        rb.gravityScale = originalGravityScale;

        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

        isDashing = false;

        float elapsed = 0f;

        while (elapsed < dashCoolDown)
        {
            elapsed += Time.deltaTime;
            float normalized = elapsed / dashCoolDown;
            playerController.PlayerHUD.UpdateDashGauge(normalized);
            yield return null;
        }

        isDashOnCoolDown = false;

        dashCo = null;
    }

    public void ApplyKnockBack(float _direction)
    {
        if(isKnockingBack || !canKnockBack) { return; }

        if (knockBackCo != null)
        {
            StopCoroutine(knockBackCo);
        }

        knockBackCo = StartCoroutine(SetKnockBack(_direction));
    }

    private IEnumerator SetKnockBack(float _direction)
    {
        canKnockBack = false;

        isKnockingBack = true;

        FaceAttackSource(_direction);

        playerController.PlayerVFX.PlayHitVFX(knockBackDuration + knockBackCoolDown);
        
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

    private void HandleFlip(float _movementHorizontal)
    {
        if(_movementHorizontal > 0 && !facingRight)
        {
            Flip();
        }
        else if(_movementHorizontal < 0 && facingRight)
        {
            Flip();
        }
    }

    private void Flip()
    {
        facingDir *= -1;
        facingRight = !facingRight;
        transform.Rotate(0, 180, 0);
    }
}
