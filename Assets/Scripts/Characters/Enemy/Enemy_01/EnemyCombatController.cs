using UnityEngine;

public class EnemyCombatController : EntityCombatController
{
    private EnemyController enemyController;

    [Header("Combat Parameters")]
    [SerializeField] protected float battleStateRange = 3f;

    [Header("Attack Parameters")]
    [SerializeField] protected float attackStateRange = 1.5f;

    [Header("Player Tracking Settings")]
    [SerializeField] private float lostPlayerTimer = 2f;
    public Transform Player { get; private set; }
    private float lostPlayerCounter;

    public float BattleStateRange { get => battleStateRange; }
    public float AttackStateRange { get => attackStateRange; }

    protected override void Awake()
    {
        base.Awake();
        enemyController = GetComponent<EnemyController>();
    }

    public override void ApplyDamage()
    {
        base.ApplyDamage();

        SortingAttackSound();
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

    public void UpdatePlayerTracking(EnemyCollisionController enemyCollision)
    {
        if (enemyCollision.isPlayerIdentified)
        {
            lostPlayerCounter = lostPlayerTimer;
            Player = enemyCollision.detectedPlayer;
            return;
        }

        lostPlayerCounter -= Time.deltaTime;

        if (lostPlayerCounter <= 0)
        {
            Player = null;
        }
    }
}
