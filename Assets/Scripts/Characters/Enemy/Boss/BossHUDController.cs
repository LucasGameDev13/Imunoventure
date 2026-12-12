using UnityEngine;
using UnityEngine.UI;

public class BossHUDController : MonoBehaviour
{
    private BossController bossController;

    [Header("Health Bar")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Image fillImage; // opcional: se vazio, pega o Fill do Slider

    [Header("Health Colors")]
    [SerializeField] private Color healthyColor = Color.green;
    [SerializeField] private Color warningColor = Color.yellow;
    [SerializeField] private Color criticalColor = Color.red;
    [SerializeField][Range(0, 1)] private float warningThreshold = 0.6f;
    [SerializeField][Range(0, 1)] private float criticalThreshold = 0.3f;

    private void Awake()
    {
        bossController = GetComponentInParent<BossController>();

        if (fillImage == null && healthSlider != null && healthSlider.fillRect != null)
        {
            fillImage = healthSlider.fillRect.GetComponent<Image>();
        }
    }

    private void Start()
    {
        if (bossController == null) return;

        bossController.BossHealth.OnHealthChanged -= UpdateHealthBar;
        bossController.BossHealth.OnHealthChanged += UpdateHealthBar;

        // O boss começa com a vida cheia.
        UpdateHealthBar(1f);
    }

    private void OnDestroy()
    {
        // O boss (e este HUD, que é filho dele) some ao morrer.
        if (bossController == null) return;

        bossController.BossHealth.OnHealthChanged -= UpdateHealthBar;
    }

    public void UpdateHealthBar(float healthNormalized)
    {
        float value = Mathf.Clamp01(healthNormalized);

        healthSlider.normalizedValue = value;

        if (fillImage != null)
        {
            fillImage.color = GetHealthColor(value);
        }
    }

    // 100% = verde, 60% = amarelo, 30% = vermelho, com transição suave entre eles.
    private Color GetHealthColor(float normalized)
    {
        if (normalized >= warningThreshold)
        {
            float t = Mathf.InverseLerp(1f, warningThreshold, normalized);
            return Color.Lerp(healthyColor, warningColor, t);
        }

        if (normalized >= criticalThreshold)
        {
            float t = Mathf.InverseLerp(warningThreshold, criticalThreshold, normalized);
            return Color.Lerp(warningColor, criticalColor, t);
        }

        return criticalColor;
    }
}