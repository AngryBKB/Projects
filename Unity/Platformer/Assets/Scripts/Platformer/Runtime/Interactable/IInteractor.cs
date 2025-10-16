using UnityEngine;

namespace Platformer
{
    public interface IInteractor
    {
        void Action(ref InputContext context);
        void Register(IInteractable interactable);
        void Unregister(IInteractable interactable);
        bool IsInteractWith(IInteractable interactable);
        void OnInteract(IInteractable interactable, params object[] args);
        void CancelInteract(IInteractable interactable);
        void CancelCurrentInteract();
        IInteractable GetCurrentInteractable();
        bool HasInteractable(IInteractable interactable);
        Camera GetCamera();
    }
}