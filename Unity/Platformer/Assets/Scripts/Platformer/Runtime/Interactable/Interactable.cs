using UnityEngine;

namespace Platformer
{
    public class Interactable : Volume, IInteractable
    {
        [SerializeField]
        protected int priority;
        
        [SerializeField]
        protected InputType inputType = InputType.None;

        protected InteractionUI interactionUI;
        
        public bool destroyed
        {
            get
            {
                return this == null;
            }
        }

        public virtual Rigidbody platform
        {
            get
            {
                return null;
            }
        }

        protected override void Start()
        {
            base.Start();
            interactionUI = GetComponentInChildren<InteractionUI>();
        }

        public virtual void OnAction(IInteractor interactor, ref InputContext context)
        {
            
        }

        public virtual bool CanInteract(IInteractor interactor)
        {
            return true;
        }

        public virtual bool CanInteract(IInteractor interactor, in InputContext context)
        {
            return context.type == inputType && CanInteract(interactor);
        }

        public virtual void ShowInteraction(IInteractor interactor)
        {
            if (interactionUI != null)
            {
                interactionUI.Show(interactor);
            }
        }

        public virtual void HideInteraction(IInteractor interactor)
        {
            if (interactionUI != null)
            {
                interactionUI.Hide();
            }
        }

        protected override void OnTriggerEnter(Collider other)
        {
            base.OnTriggerEnter(other);
            if (other.TryGetComponent(out IInteractor interactor))
            {
                interactor.Register(this);
            }
        }

        protected override void OnTriggerExit(Collider other)
        {
            base.OnTriggerExit(other);
            if (other.TryGetComponent(out IInteractor interactor))
            {
                interactor.Unregister(this);
            }
        }

        public int GetPriority()
        {
            return priority;
        }

        public void SetPriority(int value)
        {
            priority = value;
        }

        public InputType GetInputType()
        {
            return inputType;
        }
    }
}