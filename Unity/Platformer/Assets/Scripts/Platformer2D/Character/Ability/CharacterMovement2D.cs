using Platformer.Common;
using UnityEngine;

namespace Platformer2D
{
    public class CharacterMovement2D : CharacterAbility2D
    {
        public float movementSpeed = 6f;
        public float acceleration = 20f;

        public override void ProcessAbilities()
        {
 
        }

        public void AddMovement(float horizontal)
        {
            controller.SetHorizontalForce(Mathf.Lerp(controller.Speed.x, horizontal * movementSpeed, Time.deltaTime * acceleration));
            if (horizontal < 0 || horizontal > 0)
            {
                character.FlipModel((Direction2)Mathf.Sign(horizontal));
            }
        }
    }
}