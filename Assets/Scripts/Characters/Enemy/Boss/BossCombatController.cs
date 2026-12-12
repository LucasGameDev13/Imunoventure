using UnityEngine;

public enum BossSpecial { Dash, Summon }

public class BossCombatController : EntityCombatController
{
    [Header("Player Tracking")]
    private PlayerController playerController;
    public Transform Player => playerController != null ? playerController.transform : null;
    public bool IsPlayerAlive => playerController != null && !playerController.PlayerHealth.IsDead;

    [Header("Phase Settings")]
    [SerializeField][Range(0, 1)] private float phaseTwoHealthThreshold = 0.5f;
    [SerializeField][Range(0, 1)] private float phaseTwoCooldownMultiplier = 0.7f;
    public bool IsPhaseTwo { get; private set; }
    public float CooldownMultiplier => IsPhaseTwo ? phaseTwoCooldownMultiplier : 1f;

    [Header("Special Attacks (sorteio nos nós)")]
    [SerializeField] private int[] specialNodes = { 1, 5 };
    [SerializeField][Range(0, 1)] private float specialChance = 0.5f;
    [SerializeField] private float specialCooldown = 8f;
    [SerializeField] private float restDuration = 3.5f;
    [SerializeField] private float returnSpeedMultiplier = 1.5f;


    private float specialCooldownTimer;

    public int[] SpecialNodes => specialNodes;
    public float RestDuration => restDuration * CooldownMultiplier;
    public float ReturnSpeedMultiplier => returnSpeedMultiplier;


    [Header("Spit Attack")]
    [SerializeField] private GameObject spitProjectilePrefab;
    [SerializeField] private Transform spitPoint;
    [SerializeField] private float spitProjectileSpeed = 8f;
    [SerializeField] private float spitCooldown = 4f;
    public float SpitCooldown => spitCooldown;

    [Header("Dash Attack")]
    [SerializeField] private float dashSpeed = 9f;
    [SerializeField] private float dashMaxDuration = 1f;
    [SerializeField] private float biteRange = 1.5f;
    public float DashSpeed => dashSpeed;
    public float DashMaxDuration => dashMaxDuration;
    public float BiteRange => biteRange;

    [Header("Summon Attack")]
    [SerializeField] private GameObject[] summonEnemyPrefabs;
    [SerializeField] private Transform[] summonPoints;
    [SerializeField] private int enemiesPerSummon = 2;

    public PlayerController PlayerController { get => playerController; }

    protected override void Awake()
    {
        base.Awake();
        playerController = FindFirstObjectByType<PlayerController>();

        // O primeiro especial só pode acontecer depois de um tempo de luta.
        specialCooldownTimer = specialCooldown;
    }

    public void CheckPhaseTransition(float currentHealthNormalized)
    {
        if (!IsPhaseTwo && currentHealthNormalized <= phaseTwoHealthThreshold)
        {
            IsPhaseTwo = true;
        }
    }

    // ---------- Sorteio de especiais ----------

    // Chamado pelo Float a cada frame (só conta o tempo em que o boss está andando).
    public void TickSpecialCooldown(float deltaTime)
    {
        if (specialCooldownTimer > 0f)
        {
            specialCooldownTimer -= deltaTime;
        }
    }

    // Chamado quando o boss passa por um nó especial.
    public bool TryRollSpecial(out BossSpecial special)
    {
        special = BossSpecial.Dash;

        if (specialCooldownTimer > 0f) return false;
        if (Random.value > specialChance) return false;

        special = Random.value < 0.7f ? BossSpecial.Dash : BossSpecial.Summon;
        specialCooldownTimer = specialCooldown * CooldownMultiplier;

        return true;
    }

    // ---------- Ataques ----------

    // Um tiro de catarro, mirado no player (Animation Event StateTriggerSpitCalled).
    public void SpawnSpitProjectile()
    {
        if (Player == null || spitProjectilePrefab == null) return;

        Vector2 direction = (Player.position - spitPoint.position).normalized;

        GameObject projectile = Instantiate(spitProjectilePrefab, spitPoint.position, Quaternion.identity);

        if (projectile.TryGetComponent(out BossSpitProjectile spit))
        {
            spit.SetUp(direction, spitProjectileSpeed, damageAmount, IsPhaseTwo);
        }
    }

    // A mordida reaproveita ApplyDamage() herdado (Animation Event StateTriggerBiteCalled).

    // Invoca inimigos em pontos distintos, sorteados entre os pontos de spawn da cena.
    public void SummonEnemies()
    {
        if (summonEnemyPrefabs == null || summonEnemyPrefabs.Length == 0) return;
        if (summonPoints == null || summonPoints.Length == 0) return;

        int[] indices = new int[summonPoints.Length];

        for (int i = 0; i < indices.Length; i++)
        {
            indices[i] = i;
        }

        for (int i = indices.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (indices[i], indices[j]) = (indices[j], indices[i]);
        }

        int count = Mathf.Min(enemiesPerSummon, summonPoints.Length);

        for (int i = 0; i < count; i++)
        {
            GameObject prefab = summonEnemyPrefabs[Random.Range(0, summonEnemyPrefabs.Length)];
            Instantiate(prefab, summonPoints[indices[i]].position, Quaternion.identity);
        }
    }
}