using Animancer;
using UnityEngine;

namespace Platformer.Example
{
    public class LocomotionTransition : CharacterTransition
    {
        [SerializeField]
        private LinearMixerTransition transition;
        
        public float parameter
        {
            get
            {
                return transition.State.Parameter;
            }
            set
            {
                transition.State.Parameter = value;
            }
        }

        public override bool CanEnter()
        {
            var movement = animancer.GetCharacterMovement();
            if (movement.GetMovementMode() == MovementMode.Walking)
            {
                return true;
            }
            
            return false;
        }

        public override void Enter()
        {
            animancer.Play(transition, 0.25f);
        }

        public override void OnMove()
        {
            var movement = animancer.GetCharacterMovement();
            parameter = movement.GetLateralSpeed();
        }
    }
}