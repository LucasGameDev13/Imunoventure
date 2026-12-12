using UnityEngine;

public class PlayerCombatController : EntityCombatController
{
    private PlayerController playerController;

    [Header("Attack Settings")]
    [Tooltip("Must match the exact number of combo attacks that exist in the Animator/combo sequence.")]
    [SerializeField] private int attackComboAmount = 3;

    [Tooltip("Time (in seconds) without landing another attack before the combo resets back to the first hit.")]
    [SerializeField] private float attackComboResetTime = 1f;

    [Tooltip("Minimum time (in seconds) that must pass between one attack and the next in the combo sequence.")]
    [SerializeField] private float attackComboCooldown = 0.3f;

    private int currentAttackComboIndex = 0;
    public bool IsAttackOnCooldown { get { return Time.time < lastAttackTime + attackComboCooldown; } }

    protected override void Awake()
    {
        base.Awake();

        playerController = GetComponent<PlayerController>();
    }

    private void Update()
    {
        UpdateAttackGaugeDisplay();
    }

    private void UpdateAttackGaugeDisplay()
    {
        float elapsed = Time.time - lastAttackTime;

        float normalized = Mathf.Clamp01(elapsed / attackComboCooldown);
    }

    public int GetAttackIndex()
    {
        ResetComboAttackByTimer();

        int indexToUse = currentAttackComboIndex;

        currentAttackComboIndex++;

        ResetComboAttack();

        return indexToUse;
    }

    private void ResetComboAttack()
    {
        if (currentAttackComboIndex >= attackComboAmount)
        {
            currentAttackComboIndex = 0;
        }
    }

    private void ResetComboAttackByTimer()
    {
        if(Time.time > lastAttackTime + attackComboResetTime)
        {
            currentAttackComboIndex = 0;
        }
    }

    public bool SetIsAttacking(bool _isAttacking)
    {
        return isAttacking = _isAttacking;
    }

    public override void ApplyDamage()
    {
        if (playerController.PlayerCollision.IsAttackChecked())
        {
            Collider2D[] hitEnemies = playerController.PlayerCollision.GetEnemiesInRange();

            playerController.PlayerAudio.PlayPlayerAttackAudio();

            foreach (Collider2D enemyCollider in hitEnemies)
            {
                ApplyDamageToTarget(enemyCollider, damageAmount);
            }
        }
    }
}
