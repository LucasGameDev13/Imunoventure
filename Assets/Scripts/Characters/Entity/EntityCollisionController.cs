using UnityEngine;

public class EntityCollisionController : MonoBehaviour
{
    protected EntityController entityController;

    [Header("Ground Check Settings")]
    [SerializeField] protected Transform groundCheckPoint;
    [SerializeField] protected float groundCheckDistance;
    [SerializeField] protected LayerMask groundLayer;
    [SerializeField] protected LayerMask groundPlatformLayer;

    protected bool isGroundChecked;

    [Header("Wall Check Settings")]
    [SerializeField] protected Transform wallCheckPoint;
    [SerializeField] protected float wallCheckDistance;
    [SerializeField] protected LayerMask wallLayer;
    [SerializeField] protected LayerMask wallPlatformLayer;

    protected bool isWallChecked;

    [Header("Attack Check Settings")]
    [SerializeField] protected Transform attackCheckPoint;
    [SerializeField] protected float attackRadius;
    [SerializeField] protected LayerMask enemyLayer;

    protected bool isAttackChecked;


    public Transform AttackCheck => attackCheckPoint;
    public float AttackCheckRadius => attackRadius;
    public LayerMask WhatIsAttackable => enemyLayer;



    protected virtual void Awake()
    {
        entityController = GetComponent<EntityController>();
    }

    protected virtual void FixedUpdate()
    {
        bool isOnGround = Physics2D.Raycast(groundCheckPoint.transform.position, Vector2.down, groundCheckDistance, groundLayer) ||
                          Physics2D.Raycast(groundCheckPoint.transform.position, Vector2.down, groundCheckDistance, groundPlatformLayer);

        isGroundChecked = isOnGround;

        isWallChecked = Physics2D.Raycast(wallCheckPoint.transform.position, Vector2.right * entityController.EntityMovement.FacingDir, wallCheckDistance, wallLayer) ||
                        Physics2D.Raycast(wallCheckPoint.transform.position, Vector2.right * entityController.EntityMovement.FacingDir, wallCheckDistance, wallPlatformLayer);

        isAttackChecked = Physics2D.OverlapCircle(attackCheckPoint.transform.position, attackRadius, enemyLayer);
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("GameoverArea"))
        {
            entityController.EntityHealth.FatalDamage();
        }
    }



    protected virtual void OnTriggerStay2D(Collider2D collision)
    {


    }

    protected virtual void OnTriggerExit2D(Collider2D collision)
    {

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


    protected virtual void OnDrawGizmos()
    {
#if UNITY_EDITOR
        {

            if (entityController)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(groundCheckPoint.position, groundCheckPoint.position + Vector3.down * groundCheckDistance);

                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(wallCheckPoint.position, wallCheckPoint.position + Vector3.right * entityController.EntityMovement.FacingDir * wallCheckDistance);

                Gizmos.color = Color.blue;
                Gizmos.DrawWireSphere(attackCheckPoint.position, attackRadius);
            }
        }
#endif
    }
}
