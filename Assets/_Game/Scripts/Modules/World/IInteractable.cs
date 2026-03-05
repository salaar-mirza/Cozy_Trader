namespace Modules.World
{
    public interface IInteractable
    {
        void Interact();
        string InteractionPrompt { get; } // Optional: For UI like "Press E to Open"
    }
}