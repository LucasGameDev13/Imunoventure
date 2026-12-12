using UnityEngine;

public class SpitProjectile : MonoBehaviour
{
    [Header("Spit Settings")]
    [SerializeField] protected float lifeTime = 4f;
    [SerializeField] protected LayerMask whatIsPlayer;

    [Header("Spit Explosion VFX")]
    [SerializeField] protected GameObject explosionVFX;

    protected Vector2 direction;
    protected float speed;
    protected int damage;

    public virtual void SetUp(Vector2 _direction, float _speed, int _damage)
    {
        direction = _direction;
        speed = _speed;
        damage = _damage;

        Destroy(gameObject, lifeTime);
    }

    protected virtual void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>();

        if (player != null)
        {
            HitPlayer(player);
        }
    }

    protected virtual void HitPlayer(PlayerController player)
    {
        if (player.PlayerHealth.IsInvincible) return;

        player.PlayerHealth.TakeDamage(damage);

        float knockDirection = -player.PlayerMovement.FacingDir;
        player.PlayerMovement.ApplyKnockBack(knockDirection);

        DestroyProjectile();
    }

    protected virtual void DestroyProjectile()
    {
        PlayExplosionVFX();
        Destroy(gameObject);
    }

    protected void PlayExplosionVFX()
    {
        if (explosionVFX == null) return;

        Instantiate(explosionVFX, transform.position, Quaternion.identity);
    }
}
