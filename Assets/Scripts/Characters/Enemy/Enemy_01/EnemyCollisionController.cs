using UnityEngine;

public class EnemyCollisionController : EntityCollisionController
{
    private EnemyController enemyController;
    private EnemyAudioController enemyAudio;

    [Header("Enemy Damage Collision")]
    [SerializeField] private float damageAmount = 10f;
    [SerializeField] private float damageInterval = 1f;

    [Header("Enemy Player Check (Combat)")]
    [SerializeField] protected Transform playerCheck;
    [SerializeField][Range(0, 20)] protected float playerCheckDistance;

    [Header("Enemy Audio Proximity (Audição)")]
    [SerializeField] private float audioDetectionRadius = 10f;
    [SerializeField] private LayerMask playerLayer;

    public bool isPlayerIdentified { get; private set; }
    public Transform detectedPlayer { get; private set; }

    private float nextDamageTime;

    protected override void Awake()
    {
        base.Awake();
        enemyController = GetComponent<EnemyController>();
        enemyAudio = GetComponent<EnemyAudioController>();


    }

    private void Start()
    {
        if (enemyAudio != null)
        {
            enemyAudio.PlayEnemyGrunt1Audio();
        }
    }


    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        IsPlayerIdentified();
        HandleProximityAudio();
    }

    private void HandleProximityAudio()
    {
        if (enemyAudio == null) return;

        Collider2D hit = Physics2D.OverlapCircle(transform.position, audioDetectionRadius, playerLayer);

        var grunt = enemyAudio.EnemyGrunt1Audio;

        if (hit != null)
        {
            Transform playerTransform = hit.transform;

            float distancia = Vector2.Distance(transform.position, playerTransform.position);

            float proximity = Mathf.Clamp01(1 - (distancia / audioDetectionRadius));

            if (!grunt.AudioSource.isPlaying)
            {
                enemyAudio.PlayEnemyGrunt1Audio();
            }

            enemyAudio.SetProximityVolume(enemyAudio.EnemyGrunt1Audio, proximity);
        }
        else
        {
            enemyAudio.SetProximityVolume(enemyAudio.EnemyGrunt1Audio, 0f);
        }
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

    protected void IsPlayerIdentified()
    {
        RaycastHit2D hit = Physics2D.Raycast(playerCheck.position, Vector3.right * enemyController.EnemyMovement.FacingDir, playerCheckDistance, enemyLayer);

        if (hit.collider != null)
        {
            isPlayerIdentified = true;
            detectedPlayer = hit.transform;
        }
        else
        {
            isPlayerIdentified = false;
            detectedPlayer = null;
        }
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        if (enemyController == null) { return; }
        Gizmos.color = Color.green;
        Gizmos.DrawLine(playerCheck.position, playerCheck.position + Vector3.right * enemyController.EnemyMovement.FacingDir * playerCheckDistance);

        Gizmos.color = Color.black;
        Gizmos.DrawWireSphere(transform.position, audioDetectionRadius);
    }
}
