using UnityEngine;
using UnityEngine.Tilemaps;

public class SpikeController : MonoBehaviour
{
    [SerializeField] private float damageAmount = 10f;

    [SerializeField] private float damageInterval = 1f;

    private float nextDamageTime;

    private void OnTriggerStay2D(Collider2D collision)
    {
        ApplyContactDamage(collision);
    }

    private void ApplyContactDamage(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>();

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
}
