using UnityEngine;

public class BossSpitProjectile : SpitProjectile
{
    [Header("Boss Spit Settings")]
    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private GameObject spikePrefab;

    private bool spawnsSpike;

    // Sobrecarga: o BossCombatController continua chamando SetUp com 4 argumentos.
    public void SetUp(Vector2 _direction, float _speed, int _damage, bool _spawnsSpike)
    {
        base.SetUp(_direction, _speed, _damage);
        spawnsSpike = _spawnsSpike;
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        // Chão: explode no impacto.
        if ((whatIsGround.value & (1 << collision.gameObject.layer)) != 0)
        {
            DestroyProjectile();
            return;
        }

        // Player (ou o próprio boss, que é ignorado): lógica herdada.
        base.OnTriggerEnter2D(collision);
    }

    // Vale tanto para acerto no player quanto no chão.
    protected override void DestroyProjectile()
    {
        if (spawnsSpike && spikePrefab != null)
        {
            Instantiate(spikePrefab, transform.position, Quaternion.identity);
        }

        base.DestroyProjectile();
    }
}