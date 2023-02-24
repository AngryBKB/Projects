using UnityEngine;
using UnityEngine.InputSystem;

namespace Platformer.Example
{
    public class ThirdPersonPlayerController : PlayerController
    {
        [SerializeField]
        private bool overrideInput;
    
        [SerializeField]
        private Vector2 overrideInputValue;
        
        private ThirdPersonCharacter character;
        private InputAction movementAction;
        private InputAction turnAction;
        private InputAction turnRateAction;
        
        private Vector3 prevLerpCharacterUp;
    
        protected override void Awake()
        {
            base.Awake();
            prevLerpCharacterUp = Vector3.up;
        }

        public override void Possess(Pawn inPawn)
        {
            if (gameCamera is PlayerCamera playerCamera)
            {
                if (pawn != null)
                {
                    var colliders = pawn.GetComponentsInChildren<Collider>();
                    playerCamera.RemoveIgnoreColliders(colliders);
                }

                if (inPawn != null)
                {
                    playerCamera.SetFollow(inPawn.GetFollow());
                    var colliders = inPawn.GetComponentsInChildren<Collider>();
                    playerCamera.AddIgnoreColliders(colliders);
                }
            }
            
            base.Possess(inPawn);
            character = (ThirdPersonCharacter)inPawn;
        }

        protected override void SetupInputComponent()
        {
            base.SetupInputComponent();
            movementAction = playerInput.FindAction("Movement");
            turnAction = playerInput.FindAction("Turn");
            turnRateAction = playerInput.FindAction("TurnRate");
            playerInput.BindAction("Jump", InputEvent.Pressed, JumpAction);
            playerInput.BindAction("Jump", InputEvent.Released, StopJumpAction);
            playerInput.BindAction("Crouch", InputEvent.Pressed, CrouchAction);
            playerInput.BindAction("Sprint", InputEvent.Pressed, SprintAction);
            playerInput.BindAction("Sprint", InputEvent.Released, StopSprintAction);
        }
    
        protected override void Update()
        {
            base.Update();
            UpdateTurnInput();
            UpdateMovementInput();
            SyncRotation();
        }
    
        private void UpdateTurnInput()
        {
            var targetUp = character.transform.up;
            var upDelta = Quaternion.FromToRotation(prevLerpCharacterUp, targetUp);
            if (upDelta != Quaternion.identity)
            {
                prevLerpCharacterUp = targetUp;
                AddRotationInput(upDelta);
            }
            
            var value = turnAction.ReadValue<Vector2>();
            GameSettings settings = null;
            var gameInstance = GameInstance.Get();
            if (gameInstance != null)
            {
                settings = gameInstance.GetGameSettings();
            }

            if (settings == null)
            {
                return;
            }
            
            var speed = settings.turnSpeed;
    
            if (Math.IsZero(value))
            {
                value = turnRateAction.ReadValue<Vector2>();
                speed = settings.turnRateSpeed;
            }

            if (settings.inverseHorizontal)
            {
                value.x *= -1;
            }
            
            if (settings.inverseVertical)
            {
                value.y *= -1;
            }
    
            speed *= Time.unscaledDeltaTime;
            if (Math.IsNotZero(value.x))
            {
                AddYawInput(targetUp, value.x * speed, Space.World);
            }
    
            if (Math.IsNotZero(value.y))
            {
                var angle = 90 - Vector3.Angle(GetRotation() * Vector3.forward, targetUp);
                var pitchAngle = Mathf.Clamp(value.y * speed, angle + settings.minVerticalAngle, angle + settings.maxVerticalAngle);
                AddPitchInput(pitchAngle);
            }
        }
    
        private void UpdateMovementInput()
        {
            var inputValue = movementAction.ReadValue<Vector2>();
            var movementValue = gameCamera.ProcessInputValue(inputValue);
            if (overrideInput)
            {
                movementValue = new Vector3(overrideInputValue.x, 0, overrideInputValue.y);
            }
            
            character.SetMovementInput(movementValue);
        }
    
        private void JumpAction(InputAction.CallbackContext context)
        {
            character.Jump();
        }
    
        private void StopJumpAction(InputAction.CallbackContext context)
        {
            character.StopJumping();
        }
    
        private void CrouchAction(InputAction.CallbackContext context)
        {
            if (character.GetCharacterMovement().IsCrouching())
            {
                character.GetCharacterMovement().UnCrouch();
            }
            else
            {
                character.GetCharacterMovement().Crouch();
            }
        }
    
        private void SprintAction(InputAction.CallbackContext context)
        {
            character.Sprint();
        }
        
        private void StopSprintAction(InputAction.CallbackContext context)
        {
            character.StopSprint();
        }
    }
}
