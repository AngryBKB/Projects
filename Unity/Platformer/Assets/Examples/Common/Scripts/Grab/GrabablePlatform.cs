
using UnityEngine;

namespace Platformer.Example
{
    [RequireComponent(typeof(Rigidbody))]
    public class GrabablePlatform : Interactable
    {
        private Rigidbody cachedRigidbody;

        protected override void Start()
        {
            base.Start();
            cachedRigidbody = GetComponent<Rigidbody>();
        }

        public override void OnAction(IInteractor interactor, ref InputContext context)
        {
            base.OnAction(interactor, ref context);
            var character = (Character)interactor;
            var movement = character.GetCharacterMovement();
            if (context.context.started)
            {
                movement.SetUseGravity(false);
                movement.StopMovement();
                movement.SetPlatform(cachedRigidbody);
            }
            else if (context.context.canceled)
            {
                movement.SetUseGravity(true);
                movement.SetPlatform(null);
            }
                
            context.isUsed = true;
        }

        public override bool CanInteract(IInteractor interactor)
        {
            var character = interactor as Character;
            if (character == null)
            {
                return false;
            }

            return true;
        }
    }
}