using UnityEngine;

namespace Platformer
{
    [RequireComponent(typeof(CharacterMovement))]
    public class Character : Pawn, ILateSimulator
    {
        [Header("Jumping/Falling Settings")]
        [SerializeField, Min(0)]
        private float jumpMaxHoldTime = 0.15f;
    
        [SerializeField, Min(0)]
        private float jumpInputBufferDuration = 0.15f;
    
        private bool pressedJump;
        private bool releasedJump;
        private float jumpStartTime;
        private float jumpStartInputBufferTime;
        private float lastGroundedTime;
    
        protected CharacterMovement characterMovement;
        
        public virtual int priority
        {
            get
            {
                return 0;
            }
        }

        protected virtual void OnEnable()
        {
            PhysicsSimulateSystem.Register(this);
        }
        
        protected virtual void OnDisable()
        {
            PhysicsSimulateSystem.Unregister(this);
        }
    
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
            if (characterMovement.IsOnStableGround)
            {
                lastGroundedTime = Time.time;
            }
        }
        
        public virtual void LateSimulate(float deltaTime)
        {
            characterMovement.Move(deltaTime);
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
                    jumpStartTime = Time.time;
                }
                else
                {
                    jumpStartInputBufferTime = Time.time;
                }
                
                pressedJump = false;
            }

            if (!releasedJump && Time.time - jumpStartTime < jumpMaxHoldTime && characterMovement.IsFallingUp)
            {
                var force = characterMovement.Gravity * -Time.deltaTime;
                characterMovement.AddForce(force, ForceMode.VelocityChange);
            }
        }
        
        protected virtual void OnMovementModeChangeEvent(MovementMode prevMovementMode, int prevCustomMovementMode)
        {
            var movementMode = characterMovement.MovementMode;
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

        public override Movement GetMovement()
        {
            return characterMovement;
        }

        public CharacterMovement GetCharacterMovement()
        {
            return characterMovement;
        }
    
        public virtual Vector3 GetGravity()
        {
            return characterMovement.Gravity;
        }
    
        protected virtual void OnDestroy()
        {
            characterMovement.OnMovementModeChangedEvent -= OnMovementModeChangeEvent;
            characterMovement.OnCrouchStateChangedEvent -= OnCrouchStateChangeEvent;
        }
    }
}
