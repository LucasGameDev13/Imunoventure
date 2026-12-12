using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class EntityVFXController : MonoBehaviour
{

    protected SpriteRenderer sr;

    [Header("Hit Settings")]
    [SerializeField] protected Color defaultMaterialColor;
    [SerializeField] protected Color hitMaterialColor;
    [SerializeField] protected float hitBlinkDuration;


    [Header("Instantiate Itens VFX")]
    [SerializeField] protected GameObject instantiateItensVFXPrefab;

    protected bool isHit;

    protected Coroutine hitVFXCo;

    public bool IsHit { get { return isHit; } }

    protected virtual void Awake()
    {

        sr = GetComponentInChildren<SpriteRenderer>();
    }

    protected virtual void Start()
    {
        defaultMaterialColor = sr.material.color;

    }


    public virtual void PlayHitVFX(float duration)
    {
        if (isHit) { return; }

        if (hitVFXCo != null)
        {
            StopCoroutine(hitVFXCo);
        }

        hitVFXCo = StartCoroutine(ApplyHitEffect(duration));
    }

    protected virtual IEnumerator ApplyHitEffect(float duration)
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

    public void InstantiateItensVFX(Vector3 position)
    {
        if(instantiateItensVFXPrefab != null)
        {
            GameObject itemVFX = Instantiate(instantiateItensVFXPrefab, position, Quaternion.identity);
        }
    }
}
