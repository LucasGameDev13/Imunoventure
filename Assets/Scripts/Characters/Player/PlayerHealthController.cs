using System;
using UnityEngine;

public class PlayerHealthController : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100f;

    private float currentHealth;

    public event Action<float> OnHealthChanged;

    void Start()
    {
        currentHealth = maxHealth;        
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        InvokeHealthChanged();
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        InvokeHealthChanged();
    }

    private void InvokeHealthChanged()
    {
        OnHealthChanged?.Invoke(currentHealth / maxHealth);
    }
}
