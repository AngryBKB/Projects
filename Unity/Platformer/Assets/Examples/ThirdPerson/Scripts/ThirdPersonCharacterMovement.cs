using UnityEngine;

namespace Platformer.Example.ThirdPerson
{
    public class ThirdPersonCharacterMovement : CharacterMovement
    {
        private ClimbInfo climbInfo;
        private PathPipingInfo pathPipingInfo;

        public void StartClimb(Climbable climbable)
        {
            climbInfo = new ClimbInfo
            {
                climbable = climbable,
                state = ClimbState.Grabbing,
                startPosition = cachedTransform.position,
                startRotation = cachedTransform.rotation
            };

            climbInfo.endPosition = climbable.FindClosestPointOnPath(climbInfo.startPosition, out climbInfo.overstep);
            climbInfo.endRotation = climbInfo.GetRotation();
            
            var colliders = climbable.GetComponentsInChildren<Collider>();
            foreach (var c in colliders)
            {
                if (c.isTrigger)
                {
                    continue;
                }
                
                AddIgnoreCollider(c);
            }

            maxCustomSpeed = climbable.GetMaxSpeed();
            SetPlatform(climbable.platform);
            SetMovementMode(MovementMode.Custom, (int)CustomMovementMode.Climb);
        }

        public void EndClimb()
        {
            var colliders = climbInfo.climbable.GetComponentsInChildren<Collider>();
            foreach (var c in colliders)
            {
                if (c.isTrigger)
                {
                    continue;
                }
                
                RemoveIgnoreCollider(c);
            }
            
            SetPlatform(null);
            SetMovementMode(MovementMode.Falling);
        }

        public void StartPathPiping(PathPiping pathPiping)
        {
            pathPipingInfo = new PathPipingInfo()
            {
                pathPiping = pathPiping,
                index = 0
            };
            
            pathPipingInfo.Init();
            resolveOverlaps = false;
            SetPlatform(pathPiping.platform);
            SetMaxCustomSpeed(pathPiping.GetMaxSpeed());
            SetMovementMode(MovementMode.Custom, (int)CustomMovementMode.PathPiping);
        }

        public void EndPathPiping()
        {
            resolveOverlaps = true;
            SetPlatform(null);
            SetMovementMode(MovementMode.Falling);
        }
        
        protected override void CustomMovement(float deltaTime)
        {
            base.CustomMovement(deltaTime);
            if (customMovementMode == (int)CustomMovementMode.Climb)
            {
                Climbing(deltaTime);
            }
            else if (customMovementMode == (int)CustomMovementMode.PathPiping)
            {
                PathPiping(deltaTime);
            }
        }

        private void Climbing(float deltaTime)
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
                        newVelocity = (position - updatedPosition) / deltaTime;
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
                            EndClimb();
                        }
                    }

                    break;
                case ClimbState.Grabed:
                    climbInfo.Update(updatedPosition);
                    if (Mathf.Abs(climbInfo.overstep) < 0.05f)
                    {
                        var z = pawn.GetPendingMovementInputVector().z;
                        newVelocity = climbInfo.climbable.GetDirection() * (z * maxCustomSpeed);
                    }
                    else
                    {
                        climbInfo.state = ClimbState.Releasing;
                        climbInfo.startPosition = updatedPosition;
                        climbInfo.startRotation = updatedRotation;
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

            velocity = newVelocity;
            PerformMovement(ref velocity, deltaTime);
        }

        private void PathPiping(float deltaTime)
        {
            pathPipingInfo.Update(deltaTime * maxCustomSpeed);
            velocity = (pathPipingInfo.point.position - updatedPosition) / deltaTime;
            updatedPosition = pathPipingInfo.point.position;
            //PerformMovement(ref newVelocity, deltaTime);

            if (pathPipingInfo.pathPiping.IsReacheEnd(pathPipingInfo.index))
            {
                ((IInteractor)pawn).CancelInteract(pathPipingInfo.pathPiping);
            }
        }

        public override Vector3 GetDesiredVelocity(float maxSpeed = 1)
        {
            var inputVector = pawn.GetPendingMovementInputVector();
            inputVector = inputVector.RelativeTo(GetControllerRotation(), characterUp);
            return Vector3.Normalize(inputVector) * (maxSpeed * Mathf.Clamp01(Vector3.Magnitude(inputVector)));
        }

        public override Vector3 GetInputMovementDirection()
        {
            var inputVector = pawn.GetPendingMovementInputVector();
            inputVector = inputVector.RelativeTo(GetControllerRotation(), characterUp);
            return Vector3.Normalize(inputVector);
        }

        protected override void UpdateRotation(float deltaTime)
        {
            if (IsClimbing())
            {
                switch (climbInfo.state)
                {
                    case ClimbState.Grabbing:
                    case ClimbState.Releasing:
                        updatedRotation = Quaternion.SlerpUnclamped(climbInfo.startRotation, climbInfo.endRotation, climbInfo.time / ClimbInfo.totalTime);
                        break;
                    case ClimbState.Grabed:
                        updatedRotation = climbInfo.GetRotation();
                        break;
                }
            }
            else if (movementMode == MovementMode.Custom && customMovementMode == (int)CustomMovementMode.PathPiping)
            {
                var forward = pathPipingInfo.point.forward;
                forward = Vector3.ProjectOnPlane(forward, characterUp);
                if (forward != Vector3.zero)
                {
                    updatedRotation = Quaternion.LookRotation(forward, characterUp);
                }
            }
            else
            {
                base.UpdateRotation(deltaTime);
            }
        }

        public bool IsClimbing()
        {
            return movementMode == MovementMode.Custom && customMovementMode == (int)CustomMovementMode.Climb;
        }
    }
}