using UnityEngine;

namespace Platformer.Example.ThirdPerson
{
    public partial class ThirdPersonCharacterMovement
    {
        public class ThirdPersonCharacterCustomMovementStatePlummet : ThirdPersonCharacterCustomMovementState
        {
            private float speed = 10;
            private float time = 1;
            
            public ThirdPersonCharacterCustomMovementStatePlummet(ThirdPersonCharacterMovement movement) : base(movement)
            {
            }

            public override bool CanEnter()
            {
                var movementMode = characterMovement.GetMovementMode();
                return movementMode == MovementMode.Falling || movementMode == MovementMode.Swimming;
            }

            public override void Enter()
            {
                characterMovement.SetCustomMovementMode(CustomMovementMode.Plummet);
            }

            public override void CustomMovement(float deltaTime)
            {
                characterMovement.velocity = Vector3.Normalize(characterMovement.GetGravity()) * speed;
                characterMovement.PerformMovement(ref characterMovement.velocity, deltaTime);
                if (characterMovement.IsOnStableGround())
                {
                    characterMovement.ExitPlummet();
                }

                if (characterMovement.IsInWater())
                {
                    time -= deltaTime;
                    if (time <= 0)
                    {
                        characterMovement.ExitPlummet();
                    }
                }
            }

            public override void Exit(bool resetMovementState)
            {
                if (resetMovementState)
                {
                    if (characterMovement.IsInWater())
                    {
                        characterMovement.SetMovementMode(MovementMode.Swimming);
                    }
                    else
                    {
                        characterMovement.SetMovementMode(MovementMode.Walking);
                    }
                }
            }
        }
    }
}