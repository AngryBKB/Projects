namespace Platformer
{
    public interface IInteractor
    {
        void Action(ref InputContext context);
        void Register(IInteractable interactable);
        void Unreigster(IInteractable interactable);
        bool HasInteractable(IInteractable interactable);
    }
}