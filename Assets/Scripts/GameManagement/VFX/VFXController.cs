using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class VFXController : MonoBehaviour
{
    [Header("Fade Settings")]
    [SerializeField] private Image screenFadeInFadeOutVFX;

    [Tooltip("Time for the fade conclude the process")]
    [SerializeField] private float fadeTimer;

    [Tooltip("Time for the fade to wait to become normal again")]
    [SerializeField] private float fadeDelay;

    [Tooltip("Porcentage about how much the fade shall increase and decrease (0 = Alpha 0% / 1 = Alpha 100%)")]
    [SerializeField][Range(0,1)] private float screenVFXMultiplier;

    private Coroutine fadeRoutine;

    public void PlayFadeInFadeOut(Action onScreenCovered = null)
    {
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }

        fadeRoutine = StartCoroutine(FadeInFadeOutRoutine(onScreenCovered));
    }

    private IEnumerator FadeInFadeOutRoutine(Action onScreenCovered)
    {
        yield return StartCoroutine(FadeRoutine(0f, screenVFXMultiplier));

        onScreenCovered?.Invoke();

        yield return new WaitForSecondsRealtime(fadeDelay);

        yield return StartCoroutine(FadeRoutine(screenVFXMultiplier, 0f));
    }

    private IEnumerator FadeRoutine(float from, float to)
    {
        float elapsed = 0f;

        SetAlpha(from);

        while (elapsed < fadeTimer)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / fadeTimer;
            float alpha = Mathf.Lerp(from, to, t);
            SetAlpha(alpha);
            yield return null;
        }

        SetAlpha(to);
    }

    private void SetAlpha(float alpha)
    {
        Color color = screenFadeInFadeOutVFX.color;
        color.a = alpha;
        screenFadeInFadeOutVFX.color = color;
    }
}
