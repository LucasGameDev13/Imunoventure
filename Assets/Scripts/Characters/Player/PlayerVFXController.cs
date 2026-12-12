using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PlayerVFXController : EntityVFXController
{
    private PlayerController playerController;


    [Header("Dash Trail Settings")]
    [SerializeField] private GameObject dashGhostPrefab;
    [SerializeField] private float spawnRate = 0.05f;
    private Coroutine dashTrailVFXCo;

    [Header("Death VFX Settings")]
    [SerializeField] private ParticleSystem deathVFXParticle;

    [Header("Powerup Settings")]
    [SerializeField] private Light2D powerupBloomEffect;
    [SerializeField][Range(0f, 1f)] private float powerupBlinkDuration;
    [SerializeField][Range(0f, 5f)] private float powerupBlinkIntensity;
    [SerializeField] private GameObject powerupObject;

    private float powerupBloomIntensityDefault;
    private Coroutine powerupVFXCo;
    private Coroutine powerupProgressCo;

    public event Action<float> OnPowerupProgressChanged;


    protected override void Awake()
    {
        base.Awake();
        playerController = GetComponent<PlayerController>();
    }

    protected override void Start()
    {
        base.Start();

        powerupBloomIntensityDefault = powerupBloomEffect.intensity;
    }

    #region Dash VFX

    public void PlayDashTrail(float duration)
    {
        if(dashTrailVFXCo != null)
        {
            StopCoroutine(dashTrailVFXCo);
        }

        dashTrailVFXCo = StartCoroutine(SpawnDashTrail(duration));
    }

    private IEnumerator SpawnDashTrail(float duration)
    {
        float timer = 0f;

        while (timer < duration)
        {
            ApplyDashEffect();

            yield return new WaitForSeconds(spawnRate);

            timer += spawnRate;
        }
    }

    private void ApplyDashEffect()
    {
        GameObject clone = Instantiate(dashGhostPrefab);

        GhostDashController cloneScript = clone.GetComponent<GhostDashController>();

        cloneScript.SetupCloneVFX(sr.sprite, transform.position, transform.rotation, sr.flipX);

        StartCoroutine(cloneScript.FadeoutClone());
    }

    #endregion

    #region Hit VFX


    protected override IEnumerator ApplyHitEffect(float duration)
    {
        playerController.PlayerHealth.IsInvincible = true;

        yield return StartCoroutine(base.ApplyHitEffect(duration));

        playerController.PlayerHealth.IsInvincible = false;
    }

    #endregion

    #region Powerup VFX

    public void PlayPowerupVFX(float duration)
    {
        if (powerupVFXCo != null) StopCoroutine(powerupVFXCo);
        if (powerupProgressCo != null) StopCoroutine(powerupProgressCo);

        powerupVFXCo = StartCoroutine(ApplyPowerupEffect(duration));
        powerupProgressCo = StartCoroutine(UpdatePowerupProgress(duration));
    }

    private IEnumerator ApplyPowerupEffect(float duration)
    {
        powerupObject.gameObject.SetActive(true);

        float endTime = Time.time + duration;

        while (Time.time < endTime)
        {
            powerupBloomEffect.intensity = powerupBlinkIntensity;

            yield return new WaitForSeconds(powerupBlinkDuration);

            powerupBloomEffect.intensity = powerupBloomIntensityDefault;

            yield return new WaitForSeconds(powerupBlinkDuration);
        }

        powerupBloomEffect.intensity = powerupBloomIntensityDefault;

        powerupObject.gameObject.SetActive(false);
    }

    private IEnumerator UpdatePowerupProgress(float duration)
    {
        float endTime = Time.time + duration;

        while (Time.time < endTime)
        {
            float timeLeft = endTime - Time.time;

            OnPowerupProgressChanged?.Invoke(Mathf.Clamp01(timeLeft / duration));

            yield return null;
        }

        OnPowerupProgressChanged?.Invoke(0f);
    }

    #endregion

    #region Death VFX

    public void PlayDeathVFX()
    {
        if(deathVFXParticle == null) return;
        ParticleSystem deathVFX = Instantiate(deathVFXParticle, transform.position, Quaternion.identity);
    }

    #endregion
}
