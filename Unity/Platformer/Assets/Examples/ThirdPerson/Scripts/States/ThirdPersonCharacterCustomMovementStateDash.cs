using UnityEngine;

namespace Platformer.Example.ThirdPerson
{
    public partial class ThirdPersonCharacterMovement
    {
        public class ThirdPersonCharacterCustomMovementStateDash : ThirdPersonCharacterCustomMovementState
        {
            private float impulse;
            private float time;

            public ThirdPersonCharacterCustomMovementStateDash(ThirdPersonCharacterMovement movement, float impulse, float time) : base(movement)
            {
                this.impulse = impulse;
                this.time = time;
            }

            public override void Enter()
            {
                characterMovement.useGravity = false;

                var dashDirection = characterMovement.GetInputMovementDirection();
                if (Math.IsZero(dashDirection))
                {
                    dashDirection = characterMovement.GetCharacterForward();
                }

                characterMovement.Launch(dashDirection * impulse, true, true);
                characterMovement.SetCustomMovementMode(CustomMovementMode.Dash);
            }

            public override void CustomMovement(float deltaTime)
            {
                characterMovement.PerformMovement(ref characterMovement.velocity, deltaTime);

                time -= deltaTime;
                if (time <= 0)
                {
                    characterMovement.ExitDash();
                }
            }

            public override void Exit(bool resetMovementState)
            {
                characterMovement.useGravity = true;
                characterMovement.SetVelocity(Vector3.zero);
                
                if (resetMovementState)
                {
                    characterMovement.SetMovementMode(MovementMode.Falling);
                }
            }
        }
    }
}