using UnityEngine;

namespace Platformer
{
    public interface IInteractable
    {
        bool enabled { get; }
        bool destroyed { get; }
        Rigidbody platform { get; }
        void OnAction(IInteractor interactor, ref InputContext context);
        bool CanInteract(IInteractor interactor);
        bool CanInteract(IInteractor interactor, in InputContext context);
        void ShowInteraction(IInteractor interactor);
        void HideInteraction(IInteractor interactor);
    }
}