using System.Collections;
using UnityEngine;

public class PlayerMovementController : MonoBehaviour
{
    private PlayerController playerController;
    private Rigidbody2D rb;

    [Header("Movement Settings")]
    [SerializeField] private float movementSpeed;
    [SerializeField][Range(0,1)] private float movementSpeedMultiplier = 1;

    [Header("Jump Settings")]
    [SerializeField] private float jumpForce;

    [Header("Dash Settings")]
    [SerializeField] private float dashForce;
    [SerializeField] private float dashDuration;
    [SerializeField] private float dashCoolDown;
    private bool isDashing;
    private bool isDashOnCoolDown;
    private Coroutine dashCo;

    private int facingDir = 1;

    private bool facingRight = true;

    public Rigidbody2D Rb { get { return  rb; } }
    public int FacingDir { get { return facingDir; } }
    public float MovementSpeedMultiplier { get { return movementSpeedMultiplier; } set { movementSpeedMultiplier = value; } }
    public bool IsDashing { get { return isDashing; } }
    public bool CanDash { get { return !isDashing && !isDashOnCoolDown; } }

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetPlayerJump()
    {
        if (isDashing) { return; }
        rb.AddForce(new Vector2(rb.linearVelocity.x, jumpForce), ForceMode2D.Impulse);
    }

    public void SetPlayerMovement(Vector2 _movementInput, float _movementSpeedMultiplier = 1)
    {
        if(isDashing) { return; }
        rb.linearVelocity = new Vector2(_movementInput.x * movementSpeed * _movementSpeedMultiplier, rb.linearVelocity.y);
        HandleFlip(_movementInput.x);
    }

    public void SetPlayerDash()
    {
        if (!CanDash) { return; }

        if (dashCo != null)
        {
            StopCoroutine(dashCo);
        }

        dashCo = StartCoroutine(ApplyDash());
    }

    private IEnumerator ApplyDash()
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

        yield return new WaitForSeconds(dashCoolDown);

        isDashOnCoolDown = false;

        dashCo = null;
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
