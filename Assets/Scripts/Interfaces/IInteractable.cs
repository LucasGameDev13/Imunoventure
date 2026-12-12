public interface IInteractable 
{
    public bool cancelInteraction { get; set; }
    bool IsActive => false;
    void ApplyInteraction(bool inputInteraction);
    void ExitInteraction();
}
