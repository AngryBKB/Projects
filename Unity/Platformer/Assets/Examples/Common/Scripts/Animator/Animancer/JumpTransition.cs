using Animancer;
using UnityEngine;

namespace Platformer.Example
{
    public class JumpTransition : CharacterTransition
    {
        [SerializeField]
        private ClipTransition jumpStartTransition;

        [SerializeField]
        private ClipTransition jumpAirTransition;

        [SerializeField]
        private ClipTransition jumpLandTransition;

        private State state = State.None;

        private enum State
        {
            None,
            Start,
            Air,
            Land,
        }

        public override void Init(CharacterAnimancer anim)
        {
            base.Init(anim);
            jumpStartTransition.Events.OnEnd += OnJumpStartEnd;
            jumpLandTransition.Events.OnEnd += OnJumpLandEnd;
        }

        public override bool CanEnter()
        {
            var movement = animancer.GetCharacterMovement();
            if (movement.GetMovementMode() == MovementMode.Falling)
            {
                return true;
            }
            
            return false;
        }

        public override void Enter()
        {
            if (animancer.GetCharacter().wasJumpedThisFrame)
            {
                PlayJumpStart();
            }
            else
            {
                PlayJumpAir();
            }
        }

        public override void OnUpdate()
        {
            state = State.None;
            var movement = animancer.GetCharacterMovement();
            if (movement.GetMovementMode() == MovementMode.Walking)
            {
                var verticalSpeed = Vector3.Dot(movement.GetPrevVelocity(), movement.GetCharacterUp());
                if (verticalSpeed < -1)
                {
                    var input = movement.GetPendingInputVector();
                    if (Math.IsZero(input))
                    {
                        PlayJumpLand();
                    }
                }
            }
        }

        public override void OnMove()
        {
            if (state == State.Land)
            {
                var movement = animancer.GetCharacterMovement();
                var input = movement.GetPendingInputVector();
                if (Math.IsNotZero(input))
                {
                    animancer.ChangeTransition();
                }
            }
        }

        public override bool CanExit()
        {
            if (state == State.Land)
            {
                var movement = animancer.GetCharacterMovement();
                var input = movement.GetPendingInputVector();
                if (Math.IsZero(input))
                {
                    return false;
                }
            }
            
            return true;
        }
        
        public override void Exit()
        {
            state = State.None;
        }

        private void PlayJumpStart()
        {
            animancer.Play(jumpStartTransition, 0.1f);
            state = State.Start;
        }
        
        private void PlayJumpAir()
        {
            animancer.Play(jumpAirTransition, 0.25f);
            state = State.Air;
        }

        private void PlayJumpLand()
        {
            animancer.Play(jumpLandTransition, 0.25f);
            state = State.Land;
        }

        private void OnJumpStartEnd()
        {
            if (state == State.Start)
            {
                PlayJumpAir();
            }
        }

        private void OnJumpLandEnd()
        {
            if (state == State.Land)
            {
                state = State.None;
                animancer.ChangeTransition();
            }
        }
    }
}