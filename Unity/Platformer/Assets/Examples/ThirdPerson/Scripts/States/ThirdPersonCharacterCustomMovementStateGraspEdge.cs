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

            public override void UpdateRotation(float deltaTime)
            {
                
            }

            public override void CustomMovement(float deltaTime)
            {
                var desiredVelocity = GetDesiredVelocity();
                var performVelocity = CalcVelocity(characterMovement.velocity, desiredVelocity, characterMovement.maxCustomSpeed, 0, characterMovement.maxAcceleration, characterMovement.walkingDeceleration, deltaTime, false, characterMovement.pendingRequestVelocity.hasValue, characterMovement.pendingRequestVelocity.value);
                
                var remainingDistance = Vector3.Magnitude(performVelocity) * deltaTime;
                
                var iteration = 0;
                const float collisionOffset = ContactOffset * 2;
                while (iteration < MaxCollisionsIteration && remainingDistance > 0)
                {
                    var distanceSqr = Vector3.SqrMagnitude(performVelocity);
                    if (Math.IsZero(distanceSqr))
                    {
                        break;
                    }

                    var direction = performVelocity / Mathf.Sqrt(distanceSqr);
                    var isHit = characterMovement.CollisionSweep(characterMovement.updatedPosition, characterMovement.updatedRotation, direction, remainingDistance, out var hit);
                    if (!isHit)
                    {
                        break;
                    }
                    
                    var movementDistance = Mathf.Max(0, hit.distance - collisionOffset);
                    if (movementDistance > 0)
                    {
                        var movementPosition = direction * movementDistance;
                        characterMovement.updatedPosition += movementPosition;
                        remainingDistance -= movementDistance;
                    }

                    iteration += 1;
                }

                characterMovement.velocity = performVelocity;
                
                if (remainingDistance > 0)
                {
                    characterMovement.updatedPosition += Vector3.Normalize(performVelocity) * remainingDistance;
                }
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