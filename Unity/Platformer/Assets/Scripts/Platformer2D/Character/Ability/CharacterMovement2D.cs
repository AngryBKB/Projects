using Platformer.Common;
using UnityEngine;

namespace Platformer2D
{
    public class CharacterMovement2D : CharacterAbility2D
    {
        public float movementSpeed = 6f;
        public float speedAccelerationOnGround = 20f;
        public bool useSeparateDecelerationOnGround;
        public float speedDecelerationOnGround = 20f;
        public float speedAccelerationInAir = 5f;
        public bool useSeparateDecelerationInAir;
        public float speedDecelerationInAir = 5f;
        public float inputThreshold = 0.1f;

        private float inputHorizontal;

        public override void ProcessAbilities()
        {
            var acceleration = 0f;
            if (controller.State.isGrounded)
            {
                if (inputHorizontal == 0 && (character.State == CharacterState.Walking || character.State == CharacterState.Falling))
                {
                    character.ChangeState(CharacterState.Idle);
                }

                if (inputHorizontal != 0 && (character.State == CharacterState.Falling || character.State == CharacterState.Idle))
                {
                    character.ChangeState(CharacterState.Walking);
                }

                acceleration = useSeparateDecelerationOnGround && Mathf.Abs(inputHorizontal) < inputThreshold ? speedDecelerationOnGround : speedAccelerationOnGround;
            }
            else
            {
                if (character.State == CharacterState.Idle || character.State == CharacterState.Walking ||
                    character.State == CharacterState.Jumping && controller.Speed.y <= 0)
                {
                    character.ChangeState(CharacterState.Falling);
                }
                
                acceleration = useSeparateDecelerationInAir && Mathf.Abs(inputHorizontal) < inputThreshold ? speedDecelerationInAir : speedAccelerationInAir;
            }

            character.FlipModel((Direction2)Mathf.Sign(inputHorizontal));
            controller.SetHorizontalForce(Mathf.Lerp(controller.Speed.x, inputHorizontal * movementSpeed, Time.deltaTime * acceleration));
        }

        public void AddMovement(float horizontal)
        {
            inputHorizontal = Mathf.Abs(horizontal) > inputThreshold ? horizontal : 0;
        }
    }
}