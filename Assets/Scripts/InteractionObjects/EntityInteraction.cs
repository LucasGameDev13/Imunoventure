using UnityEngine;
using UnityEngine.UI;

public abstract class EntityInteraction : MonoBehaviour, IInteractable
{
    [Header("Close Button (opcional)")]
    [SerializeField] protected Button closeButton;

    protected bool isActive;
    protected virtual bool CloseOnExit => false;
    public bool cancelInteraction { get; set; }

    public bool IsActive => isActive;

    protected virtual void Awake()
    {
        if (closeButton != null) closeButton.onClick.AddListener(ForceClose);
    }

    protected virtual void OnDestroy()
    {
        if (closeButton != null) closeButton.onClick.RemoveListener(ForceClose);
    }

    public virtual void ApplyInteraction(bool inputInteraction)
    {
        if (!inputInteraction) return;

        isActive = !isActive;

        if (isActive) OnInteract();
        else OffInteract();
    }

    public void ExitInteraction()
    {
        if (!isActive || !CloseOnExit) return;

        isActive = false;
        OffInteract();
    }

    public void ForceClose()
    {
        if (!isActive) return;

        isActive = false;
        OffInteract();
    }

    protected abstract void OnInteract();
    protected abstract void OffInteract();
}
