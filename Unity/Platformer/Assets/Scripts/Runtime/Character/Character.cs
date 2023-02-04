using UnityEngine;

namespace Platformer
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterMovement))]
    public class Character : Pawn
    {
        [Header("Jumping/Falling Settings")]
        [SerializeField, Min(0)]
        private float jumpEarlyReleaseGravityModifier = 2;
    
        [SerializeField, Min(0)]
        private float jumpInputBufferDuration = 0.15f;
    
        private bool pressedJump;
        private bool releasedJump;
        private float jumpMaxUpTime;
        private float jumpPressedTimer;
        private float jumpStartTime;
        private float jumpStartInputBufferTime;
        private float lastGroundedTime;
    
        protected CharacterMovement characterMovement;
    
        protected virtual void Awake()
        {
            characterMovement = GetComponent<CharacterMovement>();
            characterMovement.OnMovementModeChangedEvent += OnMovementModeChangeEvent;
            characterMovement.OnCrouchStateChangedEvent += OnCrouchStateChangeEvent;
        }
    
        protected virtual void Update()
        {
            
        }
    
        protected virtual void FixedUpdate()
        {
            CheckJumpInput();
            if (characterMovement.IsOnStableGround())
            {
                lastGroundedTime = Time.time;
            }
        }
        
        public void Jump()
        {
            pressedJump = true;
            releasedJump = false;
        }
    
        public void StopJumping()
        {
            releasedJump = true;
        }
    
        private void CheckJumpInput()
        {
            if (pressedJump)
            {
                var success = characterMovement.Jump();
                if (success)
                {
                    jumpPressedTimer = 0;
                    jumpMaxUpTime = characterMovement.GetFallingUpDesiredTime();
                    jumpStartTime = Time.time;
                }
                else
                {
                    jumpStartInputBufferTime = Time.time;
                }
                
                pressedJump = false;
            }
            
            jumpPressedTimer += Time.deltaTime;
            if (releasedJump && jumpPressedTimer < jumpMaxUpTime && characterMovement.IsFallingUp())
            {
                var force = characterMovement.GetGravity() * (jumpEarlyReleaseGravityModifier * Time.deltaTime);
                characterMovement.AddForce(force, ForceMode.VelocityChange);
            }
        }
        
        protected virtual void OnMovementModeChangeEvent(MovementMode prevMovementMode, int prevCustomMovementMode)
        {
            var movementMode = characterMovement.GetMovementMode();
            if (movementMode == MovementMode.Walking && prevMovementMode != MovementMode.Walking)
            {
                if (jumpStartInputBufferTime > 0 && Time.time - jumpStartInputBufferTime <= jumpInputBufferDuration)
                {
                    //Jump();
                    pressedJump = true;
                }
            }
        }
        
        protected virtual void OnCrouchStateChangeEvent(bool isCrouching, float height)
        {
            
        }
    
        public CharacterMovement GetCharacterMovement()
        {
            return characterMovement;
        }
    
        public virtual Vector3 GetGravity()
        {
            return characterMovement.GetGravity();
        }
    
        protected virtual void OnDestroy()
        {
            characterMovement.OnMovementModeChangedEvent -= OnMovementModeChangeEvent;
            characterMovement.OnCrouchStateChangedEvent -= OnCrouchStateChangeEvent;
        }
    }
}
