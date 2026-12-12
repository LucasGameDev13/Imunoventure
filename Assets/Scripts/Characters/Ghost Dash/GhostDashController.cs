using System.Collections;
using UnityEngine;

public class GhostDashController : MonoBehaviour
{
    private SpriteRenderer sr;

    [Header("Clone VFX Settings")]
    [SerializeField] private float lifeTime = 0.5f;
    [SerializeField] private float fadeOutDuration = 0.3f;
    [SerializeField] private float alphaValue = 0.6f;
    [SerializeField] private float alphaDecreaseRate = 2.0f;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void SetupCloneVFX(Sprite _sr, Vector3 _position, Quaternion _rotation, bool _flipX)
    {
        this.sr.sprite = _sr;
        this.sr.flipX = _flipX;
        transform.position = _position;
        transform.rotation = _rotation;
    }

    public IEnumerator FadeoutClone()
    {
        float timer = 0;
        Color color = sr.color;
        color.a = alphaValue;
        sr.color = color;
        while (timer < fadeOutDuration)
        {
            timer += Time.deltaTime;
            color.a -= alphaDecreaseRate * Time.deltaTime;
            sr.color = color;
            yield return null;
        }
        Destroy(gameObject);
    }
}
