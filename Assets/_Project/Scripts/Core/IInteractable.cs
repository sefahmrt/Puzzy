public interface IInteractable
{
    string InteractionPrompt { get; }
    bool IsLockedInteraction { get; }
    void Interact(PlayerInteraction interactor);
    void SecondaryInteract(PlayerInteraction interactor);
}