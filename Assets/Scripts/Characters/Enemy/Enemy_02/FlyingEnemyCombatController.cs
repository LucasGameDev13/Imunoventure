using UnityEngine;

public class FlyingEnemyCombatController : EntityCombatController
{
    private FlyingEnemyController enemyController;

    [Header("Attack Range")]
    [SerializeField] private float attackRange = 5f;
    public float AttackRange => attackRange;

    [Header("Player Tracking Settings")]
    [SerializeField] private float lostPlayerTimer = 3f;
    private float lostPlayerCounter;
    public Transform Player { get; private set; }

    [Header("Spit Attack Settings")]
    [SerializeField] private GameObject spitProjectilePrefab;
    [SerializeField] private Transform spitPoint;
    [SerializeField] private float attackCooldown = 1f;

    [SerializeField] private float projectileSpeed = 8f;

    public float AttackCooldown => attackCooldown;

    protected override void Awake()
    {
        base.Awake();
        enemyController = GetComponent<FlyingEnemyController>();
    }

    public void UpdatePlayerTracking(FlyingEnemyCollisionController flyingCollision)
    {
        if (flyingCollision.isPlayerIdentified)
        {
            lostPlayerCounter = lostPlayerTimer;
            Player = flyingCollision.detectedPlayer;
            return;
        }

        lostPlayerCounter -= Time.deltaTime;

        if (lostPlayerCounter <= 0)
        {
            Player = null;
        }
    }

    public override void ApplyDamage()
    {
        if (Player == null || spitProjectilePrefab == null) return;

        Vector2 direction = (Player.position - spitPoint.position).normalized;

        GameObject projectile = Instantiate(spitProjectilePrefab, spitPoint.position, Quaternion.identity);

        if (projectile.TryGetComponent(out SpitProjectile spit))
        {
            spit.SetUp(direction, projectileSpeed, damageAmount);

            SortingAttackSound();
        }
    }

    private void SortingAttackSound()
    {
        int index = Random.Range(0, 3);

        switch (index)
        {
            case 0:
                enemyController.EnemyAudio.PlayEnemyCoff1Audio();

            break;

            case 1:
                enemyController.EnemyAudio.PlayEnemyCoff2Audio();

                break;
            
            case 2:
                enemyController.EnemyAudio.PlayEnemyCoff3Audio();
                break;
        }
    }
}
