using UnityEngine;

public class DamageTest : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        IDamageable damageable = collision.GetComponent<IDamageable>();

        if (damageable != null)
        {
            damageable.TakeDamage(10);

            PlayerController player = collision.GetComponent<PlayerController>();

            if (player != null)
            {
                float direction = Mathf.Sign(collision.transform.position.x - transform.position.x);
                player.PlayerMovement.ApplyKnockBack(direction);
            }
        }
    }
}
