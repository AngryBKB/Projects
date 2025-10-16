using UnityEngine;

namespace Platformer.Example.ThirdPerson
{
    public partial class ThirdPersonCharacterMovement
    {
        public class ThirdPersonCharacterCustomMovementStatePathPiping : ThirdPersonCharacterCustomMovementState
        {
            private PathPipingInfo pathPipingInfo;

            public ThirdPersonCharacterCustomMovementStatePathPiping(ThirdPersonCharacterMovement movement) : base(movement)
            {
                
            }

            public override void Enter()
            {
                pathPipingInfo = new PathPipingInfo() { pathPiping = (PathPiping)((IInteractor)characterMovement.pawn).GetCurrentInteractable(), index = 0 };

                pathPipingInfo.Init();
                characterMovement.resolveOverlaps = false;
                characterMovement.SetPlatform(pathPipingInfo.pathPiping.platform);
                characterMovement.SetMaxCustomSpeed(pathPipingInfo.pathPiping.GetMaxSpeed());
                characterMovement.SetCustomMovementMode(CustomMovementMode.PathPiping);
            }

            public override void UpdateRotation(float deltaTime)
            {
                var forward = pathPipingInfo.point.forward;
                forward = Vector3.ProjectOnPlane(forward, characterMovement.characterUp);
                if (forward != Vector3.zero)
                {
                    characterMovement.updatedRotation = Quaternion.LookRotation(forward, characterMovement.characterUp);
                }
            }

            public override void CustomMovement(float deltaTime)
            {
                pathPipingInfo.Update(deltaTime * characterMovement.maxCustomSpeed);
                characterMovement.velocity = (pathPipingInfo.point.position - characterMovement.updatedPosition) / deltaTime;
                characterMovement.updatedPosition = pathPipingInfo.point.position;
                //PerformMovement(ref newVelocity, deltaTime);

                if (pathPipingInfo.pathPiping.IsReacheEnd(pathPipingInfo.index))
                {
                    characterMovement.ExitCurrentMovementState(cancelCurrentInteract:true);
                }
            }

            public override void Exit(bool resetMovementMode)
            {
                characterMovement.resolveOverlaps = true;
                characterMovement.SetPlatform(null);

                if (resetMovementMode)
                {
                    characterMovement.SetMovementMode(MovementMode.Falling);
                }
            }
        }
    }
}