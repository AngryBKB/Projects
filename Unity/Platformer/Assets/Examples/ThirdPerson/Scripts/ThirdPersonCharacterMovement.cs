namespace Platformer.Example.ThirdPerson
{
    public partial class ThirdPersonCharacterMovement : CharacterMovement
    {
        private IThirdPersonCharacterCustomMovementState customMovementState;

        public void DoClimb(Climbable climbable)
        {
            customMovementState = new ThirdPersonCharacterCustomMovementStateClimb(this, climbable);
            customMovementState.Enter();
        }

        public void ExitClimb()
        {
            if (movementMode == MovementMode.Custom && customMovementMode == (int)CustomMovementMode.Climb)
            {
                ExitMovementState();
            }
        }

        public void DoGrab(Grabable grabable)
        {
            customMovementState = new ThirdPersonCharacterCustomMovementStateGrab(this, grabable);
            customMovementState.Enter();
        }

        public void ExitGrab()
        {
            if (movementMode == MovementMode.Custom && customMovementMode == (int)CustomMovementMode.Grab)
            {
                ExitMovementState();
            }
        }

        public void DoPathPiping(PathPiping pathPiping)
        {
            customMovementState = new ThirdPersonCharacterCustomMovementStatePathPiping(this, pathPiping);
            customMovementState.Enter();
        }

        public void ExitPathPiping()
        {
            if (movementMode == MovementMode.Custom && customMovementMode == (int)CustomMovementMode.PathPiping)
            {
                ExitMovementState();
            }
        }

        public void DoDash(float impulse, float time = 0.75f)
        {
            customMovementState = new ThirdPersonCharacterCustomMovementStateDash(this, impulse, time);
            customMovementState.Enter();
        }

        public void ExitDash()
        {
            if (movementMode == MovementMode.Custom && customMovementMode == (int)CustomMovementMode.Dash)
            {
                ExitMovementState();
            }
        }

        public void DoPlummet()
        {
            customMovementState = new ThirdPersonCharacterCustomMovementStatePlummet(this);
            customMovementState.Enter();
        }
        
        public void ExitPlummet()
        {
            if (movementMode == MovementMode.Custom && customMovementMode == (int)CustomMovementMode.Plummet)
            {
                ExitMovementState();
            }
        }

        private void ExitMovementState()
        {
            if (customMovementState != null)
            {
                customMovementState.Exit();
                customMovementState = null;
            }
        }

        private void SetCustomMovementMode(CustomMovementMode mode)
        {
            SetMovementMode(MovementMode.Custom, (int)mode);
        }

        protected override void CustomMovement(float deltaTime)
        {
            base.CustomMovement(deltaTime);
            if (customMovementState != null)
            {
                customMovementState.CustomMovement(deltaTime);
            }
        }

        protected override void UpdateRotation(float deltaTime)
        {
            if (movementMode == MovementMode.Custom)
            {
                if (customMovementState != null)
                {
                    customMovementState.UpdateRotation(deltaTime);
                }
            }
            else
            {
                base.UpdateRotation(deltaTime);
            }
        }

        protected override bool NeedCheckGround()
        {
            if (forceNoGroundTimer <= 0)
            {
                if (movementMode == MovementMode.Custom)
                {
                    return customMovementMode == (int)CustomMovementMode.Dash || customMovementMode == (int)CustomMovementMode.Dash;
                }

                return movementMode is MovementMode.Walking or MovementMode.Falling || movementMode == MovementMode.Swimming;
            }
            
            return false;
        }
    }
}