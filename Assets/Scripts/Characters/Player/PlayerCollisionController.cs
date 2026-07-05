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


    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }

    private void FixedUpdate()
    {
        isGroundChecked = Physics2D.Raycast(groundCheckPoint.transform.position, Vector2.down, groundCheckDistance, groundLayer);

        isWallChecked = Physics2D.Raycast(wallCheckPoint.transform.position, Vector2.right * playerController.PlayerMovement.FacingDir, wallCheckDistance, wallLayer);
    }

    public bool IsGroundChecked()
    {
        return isGroundChecked;
    }

    public bool IsWallChecked()
    {
        return isWallChecked;
    }

    private void OnDrawGizmos()
    {
        #if UNITY_EDITOR
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(groundCheckPoint.position, groundCheckPoint.position + Vector3.down * groundCheckDistance);

            if(playerController)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(wallCheckPoint.position, wallCheckPoint.position + Vector3.right * playerController.PlayerMovement.FacingDir * wallCheckDistance);
            }
        }
        #endif
    }
}
