using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHUDController : MonoBehaviour
{
    private PlayerController playerController;

    [SerializeField] private Image healthBarFill;

    [SerializeField] private HUDGaugeElement attackGauge;

    [SerializeField] private HUDGaugeElement dashGauge;

    [SerializeField] private HUDGaugeElement powerUpGauge;

    private void Awake()
    {
        playerController = GetComponentInParent<PlayerController>();
    }

    private void Start()
    {
        playerController.PlayerHealth.OnHealthChanged -= UpdateHealthBar;
        playerController.PlayerHealth.OnHealthChanged += UpdateHealthBar;
    }

    private void OnDisable()
    {
        playerController.PlayerHealth.OnHealthChanged -= UpdateHealthBar;
    }

    public void UpdateHealthBar(float health)
    {
        healthBarFill.fillAmount = Mathf.Clamp01(health);
    }

    public void UpdateAttackGauge(float timer) => attackGauge.UpdateGaugeTimer(timer);
    public void UpdateDashGauge(float timer) => dashGauge.UpdateGaugeTimer(timer);
    public void UpdatePowerUpGauge(float timer) => powerUpGauge.UpdateGaugeTimer(timer);


    [Serializable]
    public class HUDGaugeElement
    {
        [SerializeField] private Image fillImage;
        [SerializeField] private Image feedBackImage;
        [SerializeField] private Color[] feedBackColors;

        public void UpdateGaugeTimer(float timer)
        {
            float timerNormalized = Mathf.Clamp01(timer);

            fillImage.fillAmount = timerNormalized;

            if(timerNormalized == 1)
            {
                feedBackImage.color = feedBackColors[0];
            }
            else
            {
                feedBackImage.color = feedBackColors[1];
            }
        }
    }
}

