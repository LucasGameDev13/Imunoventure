using UnityEngine;

public class PowerupController : MonoBehaviour
{
    [SerializeField] private LayerMask enemyLayer;

    private void OnEnable()
    {
        if (GameManagerController.Instance == null) return;

        GameManagerController.Instance.AudioControl.StopCurrentBGMusic();
        GameManagerController.Instance.AudioControl.PlayPowerupAudio();
    }

    private void OnDisable()
    {
        // OnDisable também roda ao descarregar a cena, destruir o player ou fechar o jogo.
        if (!gameObject.scene.isLoaded) return;
        if (GameManagerController.Instance == null) return;

        GameManagerController.Instance.AudioControl.StopPowerupAudio();
        GameManagerController.Instance.AudioControl.PlayPreviousBGMusic();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        ApplyFatalDamage(collision);
    }

    private void ApplyFatalDamage(Collider2D collision)
    {
        bool isEnemy = (enemyLayer.value & (1 << collision.gameObject.layer)) != 0;

        if (!isEnemy) return;

        var enemyHealth = collision.GetComponentInParent<EntityHealthController>();

        if (enemyHealth != null)
        {
            enemyHealth.FatalDamage();
        }
    }

    private AudioController GetAudio()
    {
        if (GameManagerController.Instance == null) return null;

        AudioController audio = GameManagerController.Instance.AudioControl;
        return audio == null ? null : audio;
    }
}
