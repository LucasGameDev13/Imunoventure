using UnityEngine;

public class PlayerCollisionController : EntityCollisionController
{
    private PlayerController playerController;


    [Header("Interaction Check Settings")]
    [SerializeField] private GameObject interactionFeedback;
    private bool isInteractionChecked;


    private IInteractable currentInteractable;

    protected override void Awake()
    {
        base.Awake();

        playerController = GetComponent<PlayerController>();
    }

    private void Update()
    {
        bool pressed = playerController.PlayerInputs.GetPlayerInteractionInput();

        if (pressed && currentInteractable != null)
            currentInteractable.ApplyInteraction(true);

        bool locked = currentInteractable != null && currentInteractable.IsActive;
        playerController.PlayerInputs.InputActivation = !locked;
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);

        IInteractable interactable = collision.GetComponent<IInteractable>();

        ICollectible collectible = collision.GetComponent<ICollectible>();

        if (interactable != null && !interactable.cancelInteraction)
        {
            currentInteractable = interactable;
            isInteractionChecked = true;
            IsIteractionCheckedFeedback(true);
        }

        IsCollectableChecked(collectible);
    }

    

    protected override void OnTriggerStay2D(Collider2D collision)
    {
        base.OnTriggerStay2D(collision);

        IInteractable interactable = collision.GetComponent<IInteractable>();

        if (interactable == null) return;

        if (interactable.cancelInteraction)
        {
            if (currentInteractable == interactable) currentInteractable = null;
            isInteractionChecked = false;
            IsIteractionCheckedFeedback(false);
            return;
        }

        if (currentInteractable == null)
        {
            currentInteractable = interactable;
            isInteractionChecked = true;
            IsIteractionCheckedFeedback(true);
        }

        UpdateFeedbackRotation();
    }

    protected override void OnTriggerExit2D(Collider2D collision)
    {
        base.OnTriggerExit2D(collision);

        IInteractable interactable = collision.GetComponent<IInteractable>();
        if (interactable == null) return;

        if (currentInteractable == interactable) currentInteractable = null;

        isInteractionChecked = false;
        IsIteractionCheckedFeedback(false);

        if (!interactable.cancelInteraction)
            interactable.ExitInteraction();
    }

    public Collider2D[] GetEnemiesInRange()
    {
        return Physics2D.OverlapCircleAll(attackCheckPoint.position, attackRadius, enemyLayer);
    }

    public bool IsInteractionChecked()
    {
        return isInteractionChecked;
    }

    private void IsIteractionCheckedFeedback(bool isInteracted)
    {
        interactionFeedback.SetActive(isInteracted);
    }

    private void UpdateFeedbackRotation()
    {
        interactionFeedback.transform.localRotation = Quaternion.identity;

        if (playerController.PlayerMovement.FacingDir == -1)
        {
            interactionFeedback.transform.Rotate(0, 180, 0);
        }
    }

    private void IsCollectableChecked(ICollectible collectible)
    {
        if (collectible != null)
        {
            switch (collectible.TypeCollectible)
            {
                case CollectibleType.Health:
                    playerController.PlayerHealth.Heal(collectible.GetCollectibleValue());
                    GameManagerController.Instance.AudioControl.PlayCollectableHealthAudio();
                    break;

                case CollectibleType.Coin:
                    GameManagerController.Instance.GameLogicControl.AddGameScore(Mathf.RoundToInt(collectible.GetCollectibleValue()));
                    GameManagerController.Instance.AudioControl.PlayCollectableCoinAudio();
                    break;
                case CollectibleType.Powerup:
                    playerController.PlayerVFX.PlayPowerupVFX(collectible.GetCollectibleValue());
                    GameManagerController.Instance.AudioControl.PlayCollectablePowerupAudio();
                    break;
            }

            collectible.Collect();
        }
    }
}
