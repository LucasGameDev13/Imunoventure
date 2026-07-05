using System.Collections;
using UnityEngine;

public class PlayerVFXController : MonoBehaviour
{
    private SpriteRenderer sr;

    [Header("Dash Trail Settings")]
    [SerializeField] private GameObject dashGhostPrefab;
    [SerializeField] private float spawnRate = 0.05f;

    private void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    #region Dash VFX

    public void PlayDashTrail(float duration)
    {
        StartCoroutine(SpawnDashTrail(duration));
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

}
