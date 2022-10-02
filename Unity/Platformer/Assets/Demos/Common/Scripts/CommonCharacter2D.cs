using Platformer2D;
using UnityEngine;

namespace Demo
{
    public class CommonCharacter2D : Character2D
    {
        [HideInInspector] public CharacterMovement2D movement2D;
        [HideInInspector] public CharacterJump2D jump2D;

        protected override void Start()
        {
            base.Start();
            movement2D = FindAbility<CharacterMovement2D>();
            jump2D = FindAbility<CharacterJump2D>();
        }

        public void Jump(bool downPressing = false)
        {
            jump2D.Jump(downPressing);
        }

        public void JumpStop()
        {
            jump2D.JumpStop();
        }
    }
}