using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntityHealthController : MonoBehaviour, IDamageable
{
    protected EntityController entityController;

    [SerializeField] protected float maxHealth = 100f;

    [Header("Death Items")]
    [Tooltip("Value to allow the itens instantiation when the entity dies ")]
    [SerializeField] protected bool shallDropItemsOnDeath = false;
    [SerializeField] protected List<CollectibleController> deathItems = new List<CollectibleController>();


    protected float currentHealth;
    protected bool isDead;
    protected bool isInvincible;

    public bool IsDead { get { return isDead; } }
    public bool IsInvincible { get { return isInvincible; } set { isInvincible = value; } }

    protected virtual void Awake()
    {
        entityController = GetComponent<EntityController>();
    }

    protected virtual void Start()
    {
        currentHealth = maxHealth;
    }

    public virtual void TakeDamage(float amount)
    {
        if (isInvincible || isDead) { return; }

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (HandleDead(currentHealth))
        {
            isDead = true;

            Die();
        }
    }

    public virtual void FatalDamage()
    {
        if (isDead) return;

        currentHealth = 0;

        if (HandleDead(currentHealth))
        {
            isDead = true;

            Die();
        }
    }

    protected virtual bool HandleDead(float health)
    {
        if (health <= 0)
        {
            currentHealth = 0;
            return true;
        }

        return false;
    }

    protected virtual void Die()
    {
        InstantiateDeathItems();
    }

    protected virtual void InstantiateDeathItems()
    {
        if (!shallDropItemsOnDeath || deathItems == null || deathItems.Count < 3) { return; }

        // Sorteio de 0f a 1f:
        // 0.00 - 0.45 (45%) -> Moeda [0]
        // 0.45 - 0.60 (15%) -> Vida [1]
        // 0.60 - 0.65 (5%)  -> Power-up [2]
        // 0.65 - 1.00 (35%) -> Nada

        float roll = UnityEngine.Random.value;

        CollectibleController itemToSpawn = null;

        if (roll < 0.45f)
            itemToSpawn = deathItems[0];
        else if (roll < 0.60f)
            itemToSpawn = deathItems[1];
        else if (roll < 0.65f)
            itemToSpawn = deathItems[2];

        Vector3 instantiatePosition = new Vector3(transform.position.x, transform.position.y + 2f, transform.position.z);

        if (itemToSpawn != null)
        {
            if (entityController != null && entityController.EntityVFX != null)
            {
                entityController.EntityVFX.InstantiateItensVFX(instantiatePosition);
            }

            CollectibleController spawned = Instantiate(itemToSpawn, instantiatePosition, Quaternion.identity);
        }
    }
}
