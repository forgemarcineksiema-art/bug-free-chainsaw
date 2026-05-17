namespace PabloMedellin.Gameplay
{
    public interface IInteractable
    {
        string Prompt { get; }
        void Interact(InteractionController controller);
    }
}
