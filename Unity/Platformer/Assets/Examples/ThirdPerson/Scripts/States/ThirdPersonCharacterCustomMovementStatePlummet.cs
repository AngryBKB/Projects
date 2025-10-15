using UnityEngine;

namespace Platformer.Example.ThirdPerson
{
    public partial class ThirdPersonCharacterMovement
    {
        public class ThirdPersonCharacterCustomMovementStatePlummet : ThirdPersonCharacterCustomMovementState
        {
            private float speed = 10;
            
            public ThirdPersonCharacterCustomMovementStatePlummet(ThirdPersonCharacterMovement movement) : base(movement)
            {
            }

            public override void Enter()
            {
                characterMovement.SetCustomMovementMode(CustomMovementMode.Climb);
            }

            public override void CustomMovement(float deltaTime)
            {
                characterMovement.velocity = Vector3.Normalize(characterMovement.GetGravity()) * speed;
                characterMovement.PerformMovement(ref characterMovement.velocity, deltaTime);
                if (characterMovement.IsOnStableGround())
                {
                    characterMovement.ExitPlummet();
                }
            }

            public override void Exit()
            {
                characterMovement.SetMovementMode(MovementMode.Walking);
            }
        }
    }
}