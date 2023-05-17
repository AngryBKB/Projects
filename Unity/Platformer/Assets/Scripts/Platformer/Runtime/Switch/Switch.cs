using System;
using UnityEngine;
using UnityEngine.Events;

namespace Platformer
{
    public class Switch : Interactable
    {
        [SerializeField]
        private bool once;
        
        [SerializeField]
        private SwitchEvent switchEvent = new SwitchEvent();
        
        private bool isOn;
        private int num;

        [Serializable]
        public class SwitchEvent : UnityEvent<bool>
        {
            
        }
        
        public override void OnAction(IInteractor interactor, ref InputContext context)
        {
            base.OnAction(interactor, ref context);
            if (once && num >= 1)
            {
                return;
            }
            
            isOn = !isOn;
            num += 1;
            switchEvent?.Invoke(isOn);
            context.Use();
        }

        public override bool CanInteract(IInteractor interactor, in InputContext context)
        {
            return base.CanInteract(interactor, in context) && context.context.started;
        }

        public override void ShowInteraction(IInteractor interactor)
        {
            if (once && num >= 1)
            {
                return;
            }

            base.ShowInteraction(interactor);
        }

        public bool GetIsOn()
        {
            return isOn;
        }
    }
}