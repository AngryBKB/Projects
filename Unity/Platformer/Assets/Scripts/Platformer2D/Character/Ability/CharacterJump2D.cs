using Platformer.Common;
using UnityEngine;

namespace Platformer2D
{
    public class CharacterJump2D : CharacterAbility2D
    {
        public float jumpHeight = 3f;
        public int jumpNumber = 2;
        public float jumpEarlyReleaseGravityModifier = 2f;
        public float jumpOneWayPlatformsCollisionOffDuration = 0.2f;
        public float jumpMovingPlatformsCollisionOffDuration = 0.05f;
        public float inputBufferDuration = 0.15f;
        public float coyoteTime = 0.1f;
        public JumpBehaviour jumpBehaviour = JumpBehaviour.Default;

        private float doubleJumpHeight;
        private int jumpNumberLeft;
        private bool jumpFromOneWay;
        private float jumpStartTime;
        private float lastGroundedTime;
        private bool jumpReleased;
        private bool jumpDownPressing;
        private float jumpStartInputBufferTime;

        protected override void Awake()
        {
            base.Awake();
            doubleJumpHeight = jumpHeight * 2;
        }

        public override void EarlyProcessAbilities()
        {
            if (character.CharacterController.State.isGroundedThisFrame)
            {
                ResetJumpNumberLeft();
                jumpFromOneWay = false;
                jumpStartTime = 0;
            }

            if (character.CharacterController.State.isGrounded)
            {
                lastGroundedTime = Time.time;
            }
        }

        public override void ProcessAbilities()
        {
            if (jumpReleased && jumpStartTime > 0 && character.CharacterController.Speed.y > 0)
            {
                if (jumpEarlyReleaseGravityModifier > 0)
                {
                    character.CharacterController.AddVerticalForce(character.CharacterController.Parameters.gravity * jumpEarlyReleaseGravityModifier * deltaTime);
                }
                else
                {
                    character.CharacterController.SetVerticalForce(0);
                }

                if (character.State == CharacterState.Jumping)
                {
                    character.ChangeState(CharacterState.Falling);
                }
            }

            if (jumpStartInputBufferTime > 0)
            {
                if (character.CharacterController.State.isGroundedThisFrame && Time.time - jumpStartInputBufferTime <= inputBufferDuration)
                {
                    JumpInternal();
                }

                return;
            }
            
            jumpDownPressing = false;
        }

        private bool JumpInternal()
        {
            if (jumpNumberLeft <= 0 || jumpFromOneWay && (jumpBehaviour & JumpBehaviour.CanJumpWhenJumpFromOneWayPlatform) == 0)
            {
                return false;
            }
            
            if (jumpDownPressing && character.CharacterController.State.isOnOneWayPlatform && (jumpBehaviour & JumpBehaviour.CanJumpDownOnOneWayPlatform) > 0)
            {
                character.CharacterController.DisableCollisionsWithOneWayPlatforms(jumpOneWayPlatformsCollisionOffDuration);
                jumpFromOneWay = true;
            }
            else if (character.CharacterController.State.isGrounded && (jumpBehaviour & JumpBehaviour.CanJumpOnPlatform) > 0 ||
                     !character.CharacterController.State.isGrounded && ((jumpBehaviour & JumpBehaviour.CanJumpOnAir) > 0 || Time.time - lastGroundedTime < coyoteTime))
            {
                character.ChangeState(CharacterState.Jumping);
                character.CharacterController.SetVerticalForce(Mathf.Sqrt(doubleJumpHeight * Mathf.Abs(character.CharacterController.Parameters.gravity)));
                character.CharacterController.DisableCollisionsWithMovingPlatforms(jumpMovingPlatformsCollisionOffDuration);
                jumpNumberLeft -= 1;
                jumpStartTime = Time.time;
            }

            jumpDownPressing = false;
            jumpStartInputBufferTime = 0;
            return true;
        }

        public void Jump(bool downPressing = false)
        {
            jumpReleased = false;
            jumpDownPressing = downPressing;
            if (!JumpInternal())
            {
                jumpStartInputBufferTime = Time.time;
            }
        }

        public void JumpStop()
        {
            jumpReleased = true;
        }

        public void ResetJumpNumberLeft()
        {
            jumpNumberLeft = jumpNumber;
        }
    }
}