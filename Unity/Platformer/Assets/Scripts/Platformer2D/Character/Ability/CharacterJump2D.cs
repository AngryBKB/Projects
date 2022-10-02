using Platformer.Common;
using UnityEngine;

namespace Platformer2D
{
    public class CharacterJump2D : CharacterAbility2D
    {
        public float jumpHeight = 3f;
        public int jumpNumber = 2;
        public float jumpMinimumAirTime = 0.1f;
        public float jumpReleaseForceFactor = 2f;
        public float jumpOneWayPlatformsCollisionOffDuration = 0.2f;
        public float jumpMovingPlatformsCollisionOffDuration = 0.05f;
        public JumpBehaviour jumpBehaviour = JumpBehaviour.Default;

        private float doubleJumpHeight;
        private int jumpNumberLeft;
        private bool jumpFromOneWay;
        private float jumpStartTime;
        private bool jumpReleased;

        protected override void Awake()
        {
            base.Awake();
            doubleJumpHeight = jumpHeight * 2;
        }

        public override void EarlyProcessAbilities()
        {
            if (controller.state.isGroundedThisFrame)
            {
                ResetJumpNumberLeft();
                jumpFromOneWay = false;
                jumpReleased = true;
                jumpStartTime = 0;
            }
        }

        public override void ProcessAbilities()
        {
            if (jumpReleased && jumpStartTime > 0 && Time.time - jumpStartTime >= jumpMinimumAirTime &&
                controller.Speed.y > Mathf.Sqrt(Mathf.Abs(controller.Parameters.gravity)))
            {
                jumpStartTime = 0;
                jumpReleased = false;
                if (jumpReleaseForceFactor == 0f)
                {
                    controller.SetVerticalForce(0);
                }
                else
                {
                    controller.AddVerticalForce(-controller.Speed.y / jumpReleaseForceFactor);
                }
            }
        }

        public void Jump(bool downPressing = false)
        {
            jumpReleased = false;
            if (downPressing && controller.state.isOnOneWayPlatform && (jumpBehaviour & JumpBehaviour.CanJumpDownOnOneWayPlatform) > 0)
            {
                controller.DisableCollisionsWithOneWayPlatforms(jumpOneWayPlatformsCollisionOffDuration);
                jumpFromOneWay = true;
            }
            else if (jumpNumberLeft > 0 && (controller.state.isGrounded && (jumpBehaviour & JumpBehaviour.CanJumpOnPlatform) > 0 ||
                                            !controller.state.isGrounded && (jumpBehaviour & JumpBehaviour.CanJumpOnAir) > 0))
            {
                if (jumpFromOneWay && (jumpBehaviour & JumpBehaviour.CanJumpWhenJumpFromOneWayPlatform) == 0)
                {
                    return;
                }
                
                controller.SetVerticalForce(Mathf.Sqrt(doubleJumpHeight * Mathf.Abs(controller.Parameters.gravity)));
                controller.DetachMovingPlatforms();
                controller.DisableCollisionsWithMovingPlatforms(jumpMovingPlatformsCollisionOffDuration);
                jumpNumberLeft -= 1;
                jumpStartTime = Time.time;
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