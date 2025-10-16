using UnityEngine;

namespace Platformer.Example.ThirdPerson
{
    public partial class ThirdPersonCharacterMovement
    {
        public class ThirdPersonCharacterCustomMovementStateGraspEdge : ThirdPersonCharacterCustomMovementState
        {
            public ThirdPersonCharacterCustomMovementStateGraspEdge(ThirdPersonCharacterMovement movement) : base(movement)
            {
                
            }

            public override void Enter()
            {
                characterMovement.SetMaxCustomSpeed(characterMovement.graspEdgeSpeed);
            }

            public override void CustomMovement(float deltaTime)
            {
                var desiredVelocity = GetDesiredVelocity();
                characterMovement.velocity = CalcVelocity(characterMovement.velocity, desiredVelocity, characterMovement.maxCustomSpeed, 0, characterMovement.maxAcceleration, characterMovement.walkingDeceleration, deltaTime, false, characterMovement.pendingRequestVelocity.hasValue, characterMovement.pendingRequestVelocity.value);
            }
            
            private Vector3 GetDesiredVelocity(float maxSpeed = 1)
            {
                var inputX = characterMovement.pawn.GetPendingMovementInputVector().x;
                if (Math.IsZero(inputX))
                {
                    return Vector3.zero;
                }

                var right = characterMovement.updatedRotation * Vector3.right;
                return right * (maxSpeed * Math.ClampMagnitude(inputX, 1));
            }

            public override void Exit(bool resetMovementMode)
            {
                if (resetMovementMode)
                {
                    characterMovement.SetMovementMode(MovementMode.Falling);
                }
            }
        }
    }
}