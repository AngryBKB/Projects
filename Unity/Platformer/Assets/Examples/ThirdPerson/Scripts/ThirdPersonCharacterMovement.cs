namespace Platformer.Example.ThirdPerson
{
    public partial class ThirdPersonCharacterMovement : CharacterMovement
    {
        private IThirdPersonCharacterCustomMovementState customMovementState;

        public void DoClimb(Climbable climbable)
        {
            var state = new ThirdPersonCharacterCustomMovementStateClimb(this);
            state.SetInteractable(climbable);
            if (state.CanEnter())
            {
                state.Enter();
                customMovementState = state;
            }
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
            var state = new ThirdPersonCharacterCustomMovementStateGrab(this);
            state.SetInteractable(grabable);
            if (state.CanEnter())
            {
                state.Enter();
                customMovementState = state;
            }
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
            var state = new ThirdPersonCharacterCustomMovementStatePathPiping(this);
            state.SetInteractable(pathPiping);
            if (state.CanEnter())
            {
                state.Enter();
                customMovementState = state;
            }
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
            var state = new ThirdPersonCharacterCustomMovementStateDash(this, impulse, time);
            if (state.CanEnter())
            {
                state.Enter();
                customMovementState = state;
            }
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
            var state = new ThirdPersonCharacterCustomMovementStatePlummet(this);
            if (state.CanEnter())
            {
                state.Enter();
                customMovementState = state;
            }
        }
        
        public void ExitPlummet()
        {
            if (movementMode == MovementMode.Custom && customMovementMode == (int)CustomMovementMode.Plummet)
            {
                ExitMovementState();
            }
        }

        private void ExitMovementState(bool resetMovementState = true)
        {
            if (customMovementState != null)
            {
                var state = customMovementState;
                customMovementState = null;
                
                state.Exit(resetMovementState);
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
                    return customMovementMode == (int)CustomMovementMode.Dash || customMovementMode == (int)CustomMovementMode.Plummet;
                }

                return movementMode is MovementMode.Walking or MovementMode.Falling || movementMode == MovementMode.Swimming;
            }
            
            return false;
        }

        protected override void OnPreMovementModeChange(MovementMode newMovementMode, int newCustomMovementMode)
        {
            if (movementMode == MovementMode.Custom && customMovementState != null)
            {
                ExitMovementState(false);
                if (customMovementState.HasInteractable())
                {
                    customMovementState.ClearInteractable();
                }
            }
            
            base.OnPreMovementModeChange(newMovementMode, newCustomMovementMode);
        }
    }
}