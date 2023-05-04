using UnityEngine;

namespace Platformer.Example
{
    [RequireComponent(typeof(Rigidbody))]
    public class Grabable : Interactable
    {
        private Rigidbody cachedRigidbody;

        public override Rigidbody platform
        {
            get
            {
                return cachedRigidbody;
            }
        }

        protected override void Start()
        {
            base.Start();
            cachedRigidbody = GetComponent<Rigidbody>();
        }

        public override void OnAction(IInteractor interactor, ref InputContext context)
        {
            base.OnAction(interactor, ref context);
            var isInteractWith = interactor.IsInteractWith(this);
            if (context.context.started && !isInteractWith)
            {
                interactor.OnInteract(this);
            }
            else if (context.context.canceled && isInteractWith)
            {
                interactor.CancelInteract(this);
            }
                
            context.Use();
        }
    }
}