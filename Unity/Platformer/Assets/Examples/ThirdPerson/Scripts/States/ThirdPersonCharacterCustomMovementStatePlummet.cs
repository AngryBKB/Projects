using UnityEngine;

namespace Platformer.Example.ThirdPerson
{
    public partial class ThirdPersonCharacterMovement
    {
        public class ThirdPersonCharacterCustomMovementStatePlummet : ThirdPersonCharacterCustomMovementState
        {
            private readonly float speed;
            private float time;
            
            public ThirdPersonCharacterCustomMovementStatePlummet(ThirdPersonCharacterMovement movement, float speed, float time) : base(movement)
            {
                this.speed = speed;
                this.time = time;
            }

            public override bool CanEnter()
            {
                var movementMode = characterMovement.GetMovementMode();
                if (movementMode == MovementMode.Falling || movementMode == MovementMode.Swimming)
                {
                    return true;
                }
                
                if (movementMode == MovementMode.Custom)
                {
                    var customMovementMode = characterMovement.GetCustomMovementMode();
                    return customMovementMode == (int)CustomMovementMode.Dash;
                }

                return false;
            }

            public override void Enter()
            {
                characterMovement.SetCustomMovementMode(CustomMovementMode.Plummet);
            }

            public override void CustomMovement(float deltaTime)
            {
                characterMovement.velocity = Vector3.Normalize(characterMovement.gravity) * speed;
                characterMovement.PerformMovement(ref characterMovement.velocity, deltaTime);
                if (characterMovement.IsOnStableGround())
                {
                    characterMovement.ExitCurrentMovementState();
                }
                else if (characterMovement.IsInWater())
                {
                    time -= deltaTime;
                    if (time <= 0)
                    {
                        characterMovement.ExitCurrentMovementState();
                    }
                }
            }

            public override void Exit(bool resetMovementMode)
            {
                if (resetMovementMode)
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