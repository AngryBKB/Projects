using UnityEngine;

namespace Platformer.Example.ThirdPerson
{
    public partial class ThirdPersonCharacterMovement
    {
        public class ThirdPersonCharacterCustomMovementStateDash : ThirdPersonCharacterCustomMovementState
        {
            private readonly float impulse;
            private float time;

            public ThirdPersonCharacterCustomMovementStateDash(ThirdPersonCharacterMovement movement, float impulse, float time) : base(movement)
            {
                this.impulse = impulse;
                this.time = time;
            }

            public override bool CanEnter()
            {
                var movementMode = characterMovement.movementMode;
                if (movementMode == MovementMode.Walking || movementMode == MovementMode.Swimming || movementMode == MovementMode.Flying)
                {
                    return true;
                }

                if (movementMode == MovementMode.Custom)
                {
                    var customMovementMode = characterMovement.GetCustomMovementMode();
                    return customMovementMode == (int)CustomMovementMode.Plummet;
                }
                
                return false;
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
                    characterMovement.ExitCurrentMovementState();
                }
            }

            public override void Exit(bool resetMovementMode)
            {
                characterMovement.useGravity = true;
                characterMovement.SetVelocity(Vector3.zero);
                
                if (resetMovementMode)
                {
                    characterMovement.SetMovementMode(MovementMode.Falling);
                }
            }
        }
    }
}