using UnityEngine;

namespace Platformer.Example.ThirdPerson
{
    public partial class ThirdPersonCharacterMovement
    {
        public class ThirdPersonCharacterCustomMovementStateClimb : ThirdPersonCharacterCustomMovementState
        {
            private ClimbInfo climbInfo;

            public ThirdPersonCharacterCustomMovementStateClimb(ThirdPersonCharacterMovement movement) : base(movement)
            {

            }

            public override bool HasInteractable()
            {
                return true;
            }

            public override void SetInteractable(IInteractable interactable)
            {
                var climbable = (Climbable)interactable;
                climbInfo = new ClimbInfo { climbable = climbable, state = ClimbState.Grabbing, startPosition = characterMovement.GetPosition(), startRotation = characterMovement.GetRotation() };
                climbInfo.endPosition = climbable.FindClosestPointOnPath(climbInfo.startPosition, out climbInfo.overstep);
                climbInfo.endRotation = climbInfo.GetRotation();
            }

            public override void ClearInteractable()
            {
                ((IInteractor)characterMovement.pawn).CancelInteract(climbInfo.climbable);
            }

            public override void Enter()
            {
                var colliders = climbInfo.climbable.GetComponentsInChildren<Collider>();
                foreach (var c in colliders)
                {
                    if (c.isTrigger)
                    {
                        continue;
                    }

                    characterMovement.AddIgnoreCollider(c);
                }

                characterMovement.SetMaxCustomSpeed(climbInfo.climbable.GetMaxSpeed());
                characterMovement.SetPlatform(climbInfo.climbable.platform);
                characterMovement.SetCustomMovementMode(CustomMovementMode.Climb);
            }

            public override void UpdateRotation(float deltaTime)
            {
                switch (climbInfo.state)
                {
                    case ClimbState.Grabbing:
                    case ClimbState.Releasing:
                        characterMovement.updatedRotation = Quaternion.SlerpUnclamped(climbInfo.startRotation, climbInfo.endRotation, climbInfo.time / ClimbInfo.totalTime);
                        break;
                    case ClimbState.Grabed:
                        characterMovement.updatedRotation = climbInfo.GetRotation();
                        break;
                }
            }

            public override void CustomMovement(float deltaTime)
            {
                Vector3 newVelocity = Vector3.zero;
                switch (climbInfo.state)
                {
                    case ClimbState.Grabbing:
                    case ClimbState.Releasing:
                        climbInfo.time += deltaTime;
                        if (climbInfo.time < ClimbInfo.totalTime)
                        {
                            var position = Vector3.SlerpUnclamped(climbInfo.startPosition, climbInfo.endPosition, climbInfo.time / ClimbInfo.totalTime);
                            newVelocity = (position - characterMovement.updatedPosition) / deltaTime;
                        }
                        else
                        {
                            climbInfo.time = 0;
                            if (climbInfo.state == ClimbState.Grabbing)
                            {
                                climbInfo.state = ClimbState.Grabed;
                            }
                            else if (climbInfo.state == ClimbState.Releasing)
                            {
                                ((IInteractor)characterMovement.pawn).CancelInteract(climbInfo.climbable);
                            }
                        }

                        break;
                    case ClimbState.Grabed:
                        climbInfo.Update(characterMovement.updatedPosition);
                        if (Mathf.Abs(climbInfo.overstep) < 0.05f)
                        {
                            var z = characterMovement.pawn.GetPendingMovementInputVector().z;
                            newVelocity = climbInfo.climbable.GetDirection() * (z * characterMovement.maxCustomSpeed);
                        }
                        else
                        {
                            climbInfo.state = ClimbState.Releasing;
                            climbInfo.startPosition = characterMovement.updatedPosition;
                            climbInfo.startRotation = characterMovement.updatedRotation;
                            if (climbInfo.overstep > 0)
                            {
                                var top = climbInfo.climbable.GetTop();
                                climbInfo.endPosition = top.position;
                                climbInfo.endRotation = top.rotation;
                            }
                            else
                            {
                                var bottom = climbInfo.climbable.GetBottom();
                                climbInfo.endPosition = bottom.position;
                                climbInfo.endRotation = bottom.rotation;
                            }
                        }

                        break;
                }

                characterMovement.velocity = newVelocity;
                characterMovement.PerformMovement(ref characterMovement.velocity, deltaTime);
            }

            public override void Exit(bool resetMovementState)
            {
                var colliders = climbInfo.climbable.GetComponentsInChildren<Collider>();
                foreach (var c in colliders)
                {
                    if (c.isTrigger)
                    {
                        continue;
                    }

                    characterMovement.RemoveIgnoreCollider(c);
                }

                characterMovement.SetPlatform(null);

                if (resetMovementState)
                {
                    characterMovement.SetMovementMode(MovementMode.Falling);
                }
            }
        }
    }
}