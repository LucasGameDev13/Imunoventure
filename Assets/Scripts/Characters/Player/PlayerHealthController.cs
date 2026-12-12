using System;
using UnityEngine;

public class PlayerHealthController : EntityHealthController
{
    private PlayerController playerController;
    public event Action<float> OnHealthChanged;

    protected override void Awake()
    {
        base.Awake();
        playerController = GetComponent<PlayerController>();
    }

    protected override void Start()
    {
        base.Start();
        InvokeHealthChanged(); // Garante que a HUD inicia cheia
    }

    public override void TakeDamage(float amount)
    {
        if (isInvincible || isDead) { return; }

        base.TakeDamage(amount);
        playerController.PlayerAudio.PlayPlayerHitAudio();
        InvokeHealthChanged();
    }

    public override void FatalDamage()
    {
        base.FatalDamage();
        InvokeHealthChanged();
    }

    public void Heal(float amount)
    {
        if (isDead) { return; }

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        InvokeHealthChanged();
    }

    private void InvokeHealthChanged()
    {
        OnHealthChanged?.Invoke(currentHealth / maxHealth);
    }

    protected override void Die()
    {
        base.Die();
        GameManagerController.Instance?.AudioControl.PlayPlayerDeathAudio();
        playerController.PlayerStates.stateMachine.OnChangeState(playerController.PlayerStates.PlayerDead);
    }
}
