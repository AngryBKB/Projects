using System;
using System.Collections.Generic;
using UnityEngine;

namespace Platformer.Example.ThirdPerson
{
    public partial class ThirdPersonCharacterMovement : CharacterMovement
    {
        [Header("Grasp Edge Settings")]
        [SerializeField]
        protected bool checkGraspEdge = false;
        
        [SerializeField, Min(0)]
        protected float graspEdgeSweepDistance = 0.2f;

        [SerializeField, Min(0)]
        protected float graspEdgeRaycastDistance = 0.2f;

        [SerializeField, Min(0)]
        protected float graspEdgeSpeed = 2;
        
        [Header("Dash Settings")]
        [SerializeField, Min(0)]
        protected float dashImpulse = 20;

        [SerializeField, Min(0)]
        protected float dashTime = 0.75f;
        
        [Header("Plummet Settings")]
        [SerializeField, Min(0)]
        protected float plummetSpeed = 10;

        [SerializeField, Min(0)]
        protected float plummetTime = 1;
        
        private IThirdPersonCharacterCustomMovementState customMovementState;

        private readonly Dictionary<Type, IThirdPersonCharacterCustomMovementState> customMovementStates = new Dictionary<Type, IThirdPersonCharacterCustomMovementState>();

        protected override void Awake()
        {
            base.Awake();
            customMovementStates.Add(typeof(Climbable), new ThirdPersonCharacterCustomMovementStateClimb(this));
            customMovementStates.Add(typeof(Grabable), new ThirdPersonCharacterCustomMovementStateGrab(this));
            customMovementStates.Add(typeof(PathPiping), new ThirdPersonCharacterCustomMovementStatePathPiping(this));
        }

        protected override void FallingMovement(float deltaTime)
        {
            base.FallingMovement(deltaTime);
            CheckGraspEdge();
        }

        private void CheckGraspEdge()
        {
            if (!checkGraspEdge)
            {
                return;
            }
            
            var forward = updatedRotation * Vector3.forward;
            var isHit = CollisionSweep(updatedPosition, updatedRotation, forward, graspEdgeSweepDistance, out var sweepHit);
            if (!isHit || CheckIsCharacter(sweepHit.collider))
            { 
                return;
            }
            
            var topPoint = updatedPosition + updatedRotation * capsuleTop + forward * sweepHit.distance;
            isHit = CollisionRaycast(topPoint, characterDown, graspEdgeRaycastDistance, out var raycastHit);
            if (!isHit)
            {
                return;
            }

            updatedPosition += forward * (sweepHit.distance - ContactOffset * 2);
            updatedPosition += characterUp * (graspEdgeRaycastDistance - raycastHit.distance + ContactOffset * 2);

            DoGraspEdge();
        }

        public void CheckCurrentInteractableEnterCustomMovementMode()
        {
            var interactable = ((IInteractor)pawn).GetCurrentInteractable();
            if (interactable != null && customMovementStates.TryGetValue(interactable.GetType(), out var state))
            {
                DoCustomMovementModeState(state);
            }
        }

        public void CheckCurrentInteractableExitCustomMovementMode()
        {
            var interactable = ((IInteractor)pawn).GetCurrentInteractable();
            if (interactable != null && customMovementStates.TryGetValue(interactable.GetType(), out var state) && state == customMovementState)
            {
                ExitCurrentMovementState();
            }
        }
        
        public void DoDash(float impulse, float time)
        {
            var state = new ThirdPersonCharacterCustomMovementStateDash(this, impulse, time);
            DoCustomMovementModeState(state);
        }

        public void DoDash()
        {
            DoDash(dashImpulse, dashTime);
        }
        
        public void DoPlummet(float speed, float time)
        {
            var state = new ThirdPersonCharacterCustomMovementStatePlummet(this, speed, time);
            DoCustomMovementModeState(state);
        }
        
        public void DoPlummet()
        {
            DoPlummet(plummetSpeed, plummetTime);
        }

        private void DoGraspEdge()
        {
            var state = new ThirdPersonCharacterCustomMovementStateGraspEdge(this);
            DoCustomMovementModeState(state);
        }

        private void DoCustomMovementModeState(IThirdPersonCharacterCustomMovementState state)
        {
            if (state.CanEnter())
            {
                ExitCurrentMovementState(false);
                
                state.Enter();
                customMovementState = state;
            }
        }

        private void ExitCurrentMovementState(bool resetMovementMode = true, bool cancelCurrentInteract = false)
        {
            if (customMovementState != null)
            {
                var state = customMovementState;
                customMovementState = null;
                
                state.Exit(resetMovementMode);

                if (cancelCurrentInteract)
                {
                    ((IInteractor)pawn).CancelCurrentInteract();
                }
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
            if (movementMode == MovementMode.Custom)
            {
                ExitCurrentMovementState(false, true);
            }
            
            base.OnPreMovementModeChange(newMovementMode, newCustomMovementMode);
        }
    }
}