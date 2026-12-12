using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHUDController : MonoBehaviour
{
    private PlayerController playerController;

    [SerializeField] private Image healthBarFill;

    [SerializeField] private HUDGaugeElement dashGauge;

    [SerializeField] private HUDGaugeElement powerUpGauge;

    [SerializeField] private TextMeshProUGUI npcCountText;

    private void Awake()
    {
        playerController = GetComponentInParent<PlayerController>();
    }

    private void Start()
    {
        playerController.PlayerHealth.OnHealthChanged -= UpdateHealthBar;
        playerController.PlayerHealth.OnHealthChanged += UpdateHealthBar;

        playerController.PlayerVFX.OnPowerupProgressChanged -= UpdatePowerUpGauge;
        playerController.PlayerVFX.OnPowerupProgressChanged += UpdatePowerUpGauge;

        playerController.PlayerNPCTalkTrackerController.OnTalkedCountChanged -= UpdateNPCCount;
        playerController.PlayerNPCTalkTrackerController.OnTalkedCountChanged += UpdateNPCCount;

        UpdateNPCCount(playerController.PlayerNPCTalkTrackerController.TalkedCount, playerController.PlayerNPCTalkTrackerController.TotalNPCs);
    }

    private void OnDisable()
    {
        playerController.PlayerHealth.OnHealthChanged -= UpdateHealthBar;
        playerController.PlayerVFX.OnPowerupProgressChanged -= UpdatePowerUpGauge;
        playerController.PlayerNPCTalkTrackerController.OnTalkedCountChanged -= UpdateNPCCount;
    }

    public void UpdateNPCCount(int talked, int total)
    {
        npcCountText.text = $"{talked} / {total}";
    }

    public void UpdateHealthBar(float health)
    {
        healthBarFill.fillAmount = Mathf.Clamp01(health);
    }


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

            if (timerNormalized == 1)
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

