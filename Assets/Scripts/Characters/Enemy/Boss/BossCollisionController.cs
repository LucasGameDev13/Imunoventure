using UnityEngine;

public class BossCollisionController : EntityCollisionController
{
    [Header("Boss Damage Collision")]
    [SerializeField] private float damageAmount = 10f;
    [SerializeField] private float damageInterval = 1f;
    private float nextDamageTime;
    private bool contactDamageEnabled = true;

    public void SetContactDamage(bool value) => contactDamageEnabled = value;

    protected override void FixedUpdate()
    {
        // Boss não usa ground/wall check nem detecção de player.
        isAttackChecked = Physics2D.OverlapCircle(attackCheckPoint.position, attackRadius, enemyLayer);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ApplyContactDamage(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        ApplyContactDamage(collision);
    }

    private void ApplyContactDamage(Collision2D collision)
    {
        if (!contactDamageEnabled) return;

        PlayerController player = collision.gameObject.GetComponent<PlayerController>();

        if (player != null)
        {
            if (Time.time >= nextDamageTime && !player.PlayerHealth.IsInvincible)
            {
                player.PlayerHealth.TakeDamage(damageAmount);

                float direction = -player.PlayerMovement.FacingDir;

                player.PlayerMovement.ApplyKnockBack(direction);

                nextDamageTime = Time.time + damageInterval;
            }
        }
    }

    protected override void OnDrawGizmos()
    {
        if (attackCheckPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackCheckPoint.position, attackRadius);
    }
}