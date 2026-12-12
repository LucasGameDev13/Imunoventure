    using System.Collections;
using UnityEngine;

public class PlayerMovementController : EntityMovementController
{
    private PlayerController playerController;
    

    [Header("Jump Settings")]
    [SerializeField] private float jumpForce;

    [Header("Dash Settings")]
    [SerializeField] private float dashForce;
    [SerializeField] private float dashDuration;
    [SerializeField] private float dashCoolDown;
    private bool isDashing;
    private bool isDashOnCoolDown;
    private Coroutine dashCo;

    [Header("Layer Settings")]
    [SerializeField] private string defaultLayerName = "Player";
    [SerializeField] private string dashLayerName = "DashInvincible";
    private int defaultLayer;
    private int dashLayer;

    private bool skipNextJumpImpulse;


    #region Properties

    public bool IsDashing { get { return isDashing; } }
    public bool CanDash { get { return !isDashing && !isDashOnCoolDown; } }
    public bool CanBounce { get { return !isDashing && rb.linearVelocity.y < 0f; } }
    #endregion

    protected override void Awake()
    {
        base.Awake();
        playerController = GetComponent<PlayerController>();
        defaultLayer = LayerMask.NameToLayer(defaultLayerName);
        dashLayer = LayerMask.NameToLayer(dashLayerName);
    }

    public void SetPlayerJump()
    {
        if (skipNextJumpImpulse)
        {
            skipNextJumpImpulse = false;
            return;
        }

        if (isDashing || isKnockingBack || playerController.PlayerCombat.IsAttacking) { return; }
        rb.AddForce(new Vector2(rb.linearVelocity.x, jumpForce), ForceMode2D.Impulse);
    }

    public override void SetMovement(Vector2 _movementInput, float _movementSpeedMultiplier = 1)
    {
        base.SetMovement(_movementInput, _movementSpeedMultiplier);
        if (isDashing || isKnockingBack || playerController.PlayerCombat.IsAttacking ) { return; }
        rb.linearVelocity = new Vector2(_movementInput.x * movementSpeed * _movementSpeedMultiplier, rb.linearVelocity.y);
        HandleFlip(_movementInput.x);
    }

    public void SetPlayerAttackMoment(int _attackIndex)
    {
        if (isDashing || isKnockingBack) { return; }
        rb.AddForce(new Vector2(attackMovement[_attackIndex].x * facingDir, attackMovement[_attackIndex].y), ForceMode2D.Impulse);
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

    public void SetDashInvincibility(bool isInvincible)
    {
        if (isInvincible)
        {
            gameObject.layer = dashLayer;
        }
        else
        {
            gameObject.layer = defaultLayer;
        }
    }

    public void ApplyBounce(float bounceVelocity)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, bounceVelocity);
        skipNextJumpImpulse = true;
    }
}
