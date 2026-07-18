using System.Collections;
using UnityEngine;

public class PlayerVFXController : MonoBehaviour
{
    private SpriteRenderer sr;

    [Header("Dash Trail Settings")]
    [SerializeField] private GameObject dashGhostPrefab;
    [SerializeField] private float spawnRate = 0.05f;
    private Coroutine dashTrailVFXCo;

    [Header("Hit Settings")]
    [SerializeField] private Color defaultMaterialColor;
    [SerializeField] private Color hitMaterialColor;
    [SerializeField] private float hitBlinkDuration;

    private bool isHit;
    private Coroutine hitVFXCo;

    private void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        defaultMaterialColor = sr.material.color;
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

        cloneScript.SetupCloneVFX(sr.sprite, transform.position, transform.rotation, transform.localScale);

        StartCoroutine(cloneScript.FadeoutClone());
    }

    #endregion

    #region Hit VFX

    public void PlayHitVFX(float duration)
    {
        if(isHit) { return; }

        if (hitVFXCo != null)
        {
            StopCoroutine(hitVFXCo);
        }

        hitVFXCo = StartCoroutine(ApplyHitEffect(duration));
    }

    private IEnumerator ApplyHitEffect(float duration)
    {
        isHit = true;

        float timer = 0;

        while (timer < duration)
        {
            sr.material.color = hitMaterialColor;

            yield return new WaitForSeconds(hitBlinkDuration);

            sr.material.color = defaultMaterialColor;

            yield return new WaitForSeconds(hitBlinkDuration);

            timer += hitBlinkDuration * 2;
        }
        sr.material.color = defaultMaterialColor;

        isHit = false;
    }

    #endregion
}
