using UnityEngine;

public class PlayerMovementController : MonoBehaviour
{
    private Rigidbody2D rb;

    [Header("Movement Settings")]
    [SerializeField] private float movementSpeed;

    private int facingDir = 1;
    private bool facingRight = true;

    public Rigidbody2D Rb { get { return  rb; } }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetPlayerMovement(Vector2 _movementInput)
    {
        rb.linearVelocity = new Vector2(_movementInput.x * movementSpeed, rb.linearVelocity.y);
        HandleFlip(_movementInput.x);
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
