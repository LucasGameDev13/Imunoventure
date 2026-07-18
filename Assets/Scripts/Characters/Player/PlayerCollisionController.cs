using UnityEngine;

public class PlayerCollisionController : MonoBehaviour
{
    private PlayerController playerController;

    [Header("Ground Check Settings")]
    [SerializeField] private Transform groundCheckPoint;
    [SerializeField] private float groundCheckDistance;
    [SerializeField] private LayerMask groundLayer;

    private bool isGroundChecked;

    [Header("Wall Check Settings")]
    [SerializeField] private Transform wallCheckPoint;
    [SerializeField] private float wallCheckDistance;
    [SerializeField] private LayerMask wallLayer;
    
    private bool isWallChecked;

    [Header("Attack Check Settings")]
    [SerializeField] private Transform attackCheckPoint;
    [SerializeField] private float attackRadius;
    [SerializeField] private LayerMask enemyLayer;

    private bool isAttackChecked;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }

    private void FixedUpdate()
    {
        isGroundChecked = Physics2D.Raycast(groundCheckPoint.transform.position, Vector2.down, groundCheckDistance, groundLayer);

        isWallChecked = Physics2D.Raycast(wallCheckPoint.transform.position, Vector2.right * playerController.PlayerMovement.FacingDir, wallCheckDistance, wallLayer);

        isAttackChecked = Physics2D.OverlapCircle(attackCheckPoint.transform.position, attackRadius, enemyLayer);
    }

    public bool IsGroundChecked()
    {
        return isGroundChecked;
    }

    public bool IsWallChecked()
    {
        return isWallChecked;
    }

    public bool IsAttackChecked()
    {
        return isAttackChecked;
    }

    private void OnDrawGizmos()
    {
        #if UNITY_EDITOR
        {
            
            if(playerController)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(groundCheckPoint.position, groundCheckPoint.position + Vector3.down * groundCheckDistance);

                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(wallCheckPoint.position, wallCheckPoint.position + Vector3.right * playerController.PlayerMovement.FacingDir * wallCheckDistance);

                Gizmos.color = Color.blue;
                Gizmos.DrawWireSphere(attackCheckPoint.position, attackRadius);
            }
        }
        #endif
    }
}
