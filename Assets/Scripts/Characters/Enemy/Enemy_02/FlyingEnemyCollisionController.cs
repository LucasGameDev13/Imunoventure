using System.Security.Cryptography;
using UnityEngine;
using static Unity.Collections.Unicode;

public class FlyingEnemyCollisionController : EntityCollisionController
{
    private EnemyAudioController enemyAudio;

    [Header("Enemy Damage Collision")]
    [SerializeField] private float damageAmount = 10f;
    [SerializeField] private float damageInterval = 1f;

    [Header("Flying Enemy Player Check")]
    [SerializeField] private float playerDetectionRadius = 6f;
    [SerializeField] private LayerMask playerLayer;

    [Header("Flying Enemy Audio Proximity (Audição)")]
    [SerializeField] private float audioDetectionRadius = 10f;

    public bool isPlayerIdentified { get; private set; }
    public Transform detectedPlayer { get; private set; }

    private float nextDamageTime;


    protected override void Awake()
    {
        base.Awake();
        enemyAudio = GetComponent<EnemyAudioController>();
    }

    private void Start()
    {
        if (enemyAudio != null)
        {
            enemyAudio.PlayEnemyGrunt2Audio();
        }
    }


    protected override void FixedUpdate()
    {
        // Não chama base.FixedUpdate() — inimigo voador não usa ground/wall check.
        Collider2D hit = Physics2D.OverlapCircle(transform.position, playerDetectionRadius, playerLayer);

        isPlayerIdentified = hit != null;

        detectedPlayer = hit != null ? hit.transform : null;

        HandleProximityAudio();
    }

    private void HandleProximityAudio()
    {
        if (enemyAudio == null) return;

        Collider2D hitAudio = Physics2D.OverlapCircle(transform.position, audioDetectionRadius, playerLayer);

        var grunt = enemyAudio.EnemyGrunt2Audio;

        if (hitAudio != null)
        {
            Transform playerTransform = hitAudio.transform;

            float distancia = Vector2.Distance(transform.position, playerTransform.position);

            float proximity = Mathf.Clamp01(1 - (distancia / audioDetectionRadius));

            if (!grunt.AudioSource.isPlaying)
            {
                enemyAudio.PlayEnemyGrunt2Audio();
            }

            enemyAudio.SetProximityVolume(enemyAudio.EnemyGrunt2Audio, proximity);
        }
        else
        {
            enemyAudio.SetProximityVolume(enemyAudio.EnemyGrunt2Audio, 0f);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ApplyContactDamage(collision);
    }

    private void ApplyContactDamage(Collision2D collision)
    {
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
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, playerDetectionRadius);

        Gizmos.color = Color.black;
        Gizmos.DrawWireSphere(transform.position, audioDetectionRadius);
    }
}
