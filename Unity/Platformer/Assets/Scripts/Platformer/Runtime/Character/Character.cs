using UnityEngine;
using UnityEngine.Events;

namespace Platformer
{
    [RequireComponent(typeof(CharacterMovement))]
    public class Character : Pawn, ILateSimulator
    {
        [Header("Model Settings")]
        [SerializeField]
        protected CharacterModel characterModel;
        
        [Header("Simulate Settings")]
        [SerializeField]
        private bool autoSimulate = true;

        [Header("Jumping/Falling Settings")]
        [SerializeField, Min(0)]
        private int maxJumpCount = 1;

        [SerializeField, Min(0)]
        private float jumpVelocity = 10;

        [SerializeField]
        private bool canJumpOnCrouching = true;

        [SerializeField, Min(0)]
        private float jumpMaxHoldTime = 0.15f;

        [SerializeField, Min(0)]
        private float jumpInputBufferDuration = 0.15f;

        [SerializeField, Min(0)]
        private float jumpCoyoteTime = 0.1f;

        [Space(16)]
        [SerializeField]
        public UnityEvent onJumpEvent;

        [SerializeField]
        public UnityEvent<float> onMoveEvent;

        private int jumpCount;
        private bool pressedJump;
        private bool releasedJump;
        private float jumpStartTime;
        private float jumpStartInputBufferTime;
        private bool pressedCrouch;
        private float lastGroundedTime;
        public bool wasJumpedThisFrame { get; private set; }
    
        protected CharacterMovement characterMovement;

        public virtual int priority
        {
            get
            {
                return 0;
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (autoSimulate)
            {
                PhysicsSimulateSystem.Register(this);
            }
        }
    
        protected override void Awake()
        {
            base.Awake();
            characterMovement = GetComponent<CharacterMovement>();
            characterMovement.onPlatformChanged.AddListener(OnPlatformChanged);
            characterMovement.onMovementModeChanged.AddListener(OnMovementModeChange);
            characterMovement.onCrouchStateChanged.AddListener(OnCrouchStateChange);

            if (characterModel != null)
            {
                characterModel.Init(this);
            }
        }

// #if UNITY_EDITOR
//         private void OnValidate()
//         {
//             if (Application.isPlaying)
//             {
//                 if (autoSimulate)
//                 {
//                     if (!PhysicsSimulateSystem.Contains(this))
//                     {
//                         PhysicsSimulateSystem.Register(this);
//                     }
//                 }
//                 else
//                 {
//                     PhysicsSimulateSystem.Unregister(this);
//                 }   
//             }
//         }
// #endif

        public virtual void LateSimulate(float deltaTime)
        {
            Move(deltaTime);
        }

        public virtual void Move(float deltaTime)
        {
            characterMovement.Move(deltaTime);

            Jumping();
            Crouching();
            if (characterMovement.IsOnStableGround())
            {
                lastGroundedTime = Time.time;
            }

            if (onMoveEvent != null)
            {
                onMoveEvent.Invoke(deltaTime);
            }
        }
        
        protected override void OnDisable()
        {
            PhysicsSimulateSystem.Unregister(this);
            base.OnDisable();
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
    
        private void Jumping()
        {
            wasJumpedThisFrame = false;
            if (pressedJump)
            {
                var success = DoJump();
                if (success)
                {
                    jumpStartTime = Time.time;
                    onJumpEvent?.Invoke();
                }
                else
                {
                    jumpStartInputBufferTime = Time.time;
                }
                
                pressedJump = false;
            }

            if (!releasedJump && characterMovement.IsFallingUp())
            {
                var jumpHoldTime = Time.time - jumpStartTime;
                if (jumpHoldTime < jumpMaxHoldTime)
                {
                    var gravity = characterMovement.GetGravity();
                    var gravityMagnitude = Vector3.SqrMagnitude(gravity);
                    if (Math.IsNotZero(gravityMagnitude))
                    {
                        gravityMagnitude = Mathf.Sqrt(gravityMagnitude);
                        var forceDirection = -gravity / gravityMagnitude;
                        var force = Mathf.LerpUnclamped(gravityMagnitude, 0, jumpHoldTime / jumpMaxHoldTime);
                        characterMovement.AddForce(forceDirection * force, ForceMode.Acceleration);
                    }
                }
            }
        }

        public void Crouch()
        {
            pressedCrouch = true;
        }

        public void UnCrouch()
        {
            pressedCrouch = false;
        }

        private void Crouching()
        {
            if (pressedCrouch)
            {
                characterMovement.Crouch();
            }
            else
            {
                characterMovement.UnCrouch();
            }
        }
        
        protected virtual void OnPlatformChanged(Rigidbody prevPlatform)
        {
            if (prevPlatform != null)
            {
                if (prevPlatform.TryGetComponent(out ICharacterAttacher attacher))
                {
                    attacher.OnCharacterDetach(this);
                }
            }

            var platform = characterMovement.GetPlatform();
            if (platform != null)
            {
                if (platform.TryGetComponent(out ICharacterAttacher attacher))
                {
                    attacher.OnCharacterAttach(this);
                }
            }
        }
        
        protected virtual void OnMovementModeChange(MovementMode prevMovementMode, int prevCustomMovementMode)
        {
            var movementMode = characterMovement.GetMovementMode();
            if (movementMode == MovementMode.Walking)
            {
                ResetJumpCount();
                if (jumpStartInputBufferTime > 0 && Time.time - jumpStartInputBufferTime <= jumpInputBufferDuration)
                {
                    //Jump();
                    pressedJump = true;
                }
            }
            else if (movementMode == MovementMode.Swimming)
            {
                ResetJumpCount();
            }
            else if (movementMode == MovementMode.Falling)
            {
                if (prevMovementMode == MovementMode.Swimming && characterMovement.IsFallingUp())
                {
                    var tempCount = jumpCount + 1;
                    if (tempCount > maxJumpCount)
                    {
                        jumpCount = maxJumpCount;
                    }
                    else
                    {
                        jumpCount = tempCount;
                    }
                }
            }
        }
        
        protected virtual void OnCrouchStateChange(bool isCrouching, float height)
        {
            
        }

        public void Launch(Vector3 launchVelocity, bool overrideVerticalVelocity = false, bool overrideLateralVelocity = false, bool forceNoGround = true)
        {
            if (!overrideVerticalVelocity)
            {
                launchVelocity += Vector3.Project(characterMovement.GetVelocity(), characterMovement.GetCharacterUp());
            }
            
            if (!overrideLateralVelocity)
            {
                launchVelocity += Vector3.ProjectOnPlane(characterMovement.GetVelocity(), characterMovement.GetCharacterUp());
            }

            characterMovement.SetVelocity(launchVelocity);
            if (forceNoGround)
            {
                characterMovement.ForceNoGround();
            }
        }

        private bool DoJump()
        {
            if (characterMovement.IsCrouching() && (!canJumpOnCrouching || !characterMovement.UnCrouch()))
            {
                return false;
            }
            
            var movementMode = characterMovement.GetMovementMode();
            if (movementMode == MovementMode.Walking)
            {
                if (jumpCount >= maxJumpCount)
                {
                    return false;
                }
                
                jumpCount += 1;
                wasJumpedThisFrame = true;
                Launch(jumpVelocity * characterMovement.GetCharacterUp(), true);
                characterMovement.SetMovementMode(MovementMode.Falling);
            }
            else if (movementMode == MovementMode.Falling)
            {
                if (jumpCount >= maxJumpCount)
                {
                    return false;
                }
                
                if (jumpCount == 0)
                {
                    if (jumpCoyoteTime > 0 && Time.time - lastGroundedTime <= jumpCoyoteTime)
                    {
                        jumpCount += 1;
                    }
                    else
                    {
                        var tempCount = jumpCount + 2;
                        if (tempCount > maxJumpCount)
                        {
                            return false;
                        }

                        jumpCount = tempCount;
                    }
                }
                else
                {
                    jumpCount += 1;
                }
                
                Launch(jumpVelocity * characterMovement.GetCharacterUp(), true);
            }
            else if (movementMode == MovementMode.Swimming)
            {
                Launch(jumpVelocity * characterMovement.GetCharacterUp(), true);
            }

            characterMovement.ForceNoGround();
            return true;
        }

        public bool CanJump()
        {
            if (characterMovement.IsCrouching() && (!canJumpOnCrouching || !characterMovement.CheckUnCrouch()))
            {
                return false;
            }

            var movementMode = characterMovement.GetMovementMode();
            return movementMode == MovementMode.Walking || movementMode == MovementMode.Falling || movementMode == MovementMode.Swimming;
        }
        
        public void ResetJumpCount()
        {
            jumpCount = 0;
        }

        public override Transform GetFollow()
        {
            if (characterModel != null)
            {
                return characterModel.GetFollow();
            }
            
            return base.GetFollow();
        }

        public override Movement GetMovement()
        {
            return characterMovement;
        }

        public CharacterMovement GetCharacterMovement()
        {
            return characterMovement;
        }

        public Vector3 GetUp()
        {
            return characterMovement.GetCharacterUp();
        }
        
        public override Vector3 GetPosition()
        {
            return characterMovement.GetPosition();
        }

        public override void SetPosition(Vector3 position)
        {
            characterMovement.SetPosition(position);
        }

        public override Quaternion GetRotation()
        {
            return characterMovement.GetRotation();
        }

        public override void SetRotation(Quaternion rotation)
        {
            characterMovement.SetRotation(rotation);
        }

        public override void SetPositionAndRotation(Vector3 position, Quaternion rotation)
        {
            characterMovement.SetPositionAndRotation(position, rotation);
        }

        public void SetPositionAndRotationImmediate(Vector3 position, Quaternion rotation)
        {
            characterMovement.SetPositionAndRotationImmediate(position, rotation);
        }

        public virtual Vector3 GetGravity()
        {
            return characterMovement.GetGravity();
        }

        public CharacterModel GetCharacterModel()
        {
            return characterModel;
        }

        public void SetCharacterModel(CharacterModel value)
        {
            if (characterModel == value)
            {
                return;
            }

            characterModel.Init(null);
            characterModel = value;
            characterModel.Init(this);
        }

        public bool GetAutoSimulate()
        {
            return autoSimulate;
        }

        public void SetAutoSimulate(bool value)
        {
            if (autoSimulate == value)
            {
                return;
            }

            autoSimulate = value;
            if (autoSimulate)
            {
                PhysicsSimulateSystem.Register(this);
            }
            else
            {
                PhysicsSimulateSystem.Unregister(this);
            }
        }

        public int GetMaxJumpCount()
        {
            return maxJumpCount;
        }

        public void SetMaxJumpCount(int value)
        {
            if (value > 0)
            {
                maxJumpCount = value;
            }
            else
            {
                maxJumpCount = 0;
            }
        }

        public float GetJumpVelocity()
        {
            return jumpVelocity;
        }

        public void SetJumpVelocity(float value)
        {
            if (value > 0)
            {
                jumpVelocity = value;
            }
            else
            {
                jumpVelocity = 0;
            }
        }

        public bool GetCanJumpOnCrouching()
        {
            return canJumpOnCrouching;
        }
        
        public void SetCanJumpOnCrouching(bool value)
        {
            canJumpOnCrouching = value;
        }

        public float GetJumpMaxHoldTime()
        {
            return jumpMaxHoldTime;
        }
        
        public void SetJumpMaxHoldTime(float value)
        {
            if (value > 0)
            {
                jumpMaxHoldTime = value;
            }
            else
            {
                jumpMaxHoldTime = 0;
            }
        }

        public float GetJumpInputBufferDuration()
        {
            return jumpInputBufferDuration;
        }
        
        public void SetJumpInputBufferDuration(float value)
        {
            if (value > 0)
            {
                jumpInputBufferDuration = value;
            }
            else
            {
                jumpInputBufferDuration = 0;
            }
        }

        public float GetJumpCoyoteTime()
        {
            return jumpCoyoteTime;
        }

        public void SetJumpCoyoteTime(float value)
        {
            if (value > 0)
            {
                jumpCoyoteTime = value;
            }
            else
            {
                jumpCoyoteTime = 0;
            }
        }
        
        public int GetJumpCount()
        {
            return jumpCount;
        }
        
        public void UseJumpCount(int count = 1)
        {
            if (count <= 0)
            {
                return;
            }

            var tempCount = jumpCount + count;
            if (tempCount > maxJumpCount)
            {
                jumpCount = maxJumpCount;
            }
            else
            {
                jumpCount = tempCount;
            }
        }
        
        protected override void OnDestroy()
        {
            if (characterMovement != null)
            {
                characterMovement.onPlatformChanged.RemoveListener(OnPlatformChanged);
                characterMovement.onMovementModeChanged.RemoveListener(OnMovementModeChange);
                characterMovement.onCrouchStateChanged.RemoveListener(OnCrouchStateChange);
            }

            if (characterModel != null)
            {
                characterModel.Init(null);
            }
            
            base.OnDestroy();
        }
    }
}
