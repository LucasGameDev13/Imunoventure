using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class EntityCombatController : MonoBehaviour, IDamageDealer
{
    protected EntityController entityController;

    [Header("Damage Settings")]
    [SerializeField] protected int damageAmount;
    public int DamageAmount => damageAmount;

    protected float lastAttackTime;
    public float LastAttackTime { get { return lastAttackTime; } set { lastAttackTime = value; } }


    protected bool isAttacking;
    public bool IsAttacking { get { return isAttacking; } }

    protected virtual void Awake()
    {
        entityController = GetComponent<EntityController>();
    }

    public virtual void ApplyDamage()
    {
        Collider2D hit = Physics2D.OverlapCircle(
            entityController.EntityCollision.AttackCheck.position,
            entityController.EntityCollision.AttackCheckRadius,
            entityController.EntityCollision.WhatIsAttackable);

        if (hit == null) return;

        ApplyDamageToTarget(hit, damageAmount);
    }


    protected void ApplyDamageToTarget(Collider2D hit, int damage)
    {
        if (!hit.TryGetComponent(out EntityController targetEntity)) return;

        if (targetEntity.EntityVFX.IsHit) return;

        if (hit.TryGetComponent(out IDamageable damageable))
        {
            damageable.TakeDamage(damage);
        }

        float hitDirection = Mathf.Sign(targetEntity.transform.position.x - transform.position.x);

        targetEntity.EntityMovement.ApplyKnockBack(hitDirection);

        if (-hitDirection != targetEntity.EntityMovement.FacingDir)
        {
            targetEntity.EntityMovement.HandleOnlyFlip();
        }
    }
}
