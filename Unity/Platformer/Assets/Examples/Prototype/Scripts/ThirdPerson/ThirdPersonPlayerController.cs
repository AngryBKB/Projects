using UnityEngine;
using UnityEngine.InputSystem;

namespace Platformer.Example.ThirdPerson
{
    public class ThirdPersonPlayerController : PlayerController
    {
        [Header("Test")]
        [SerializeField]
        private bool overrideInput;
    
        [SerializeField]
        private Vector2 overrideInputValue;

        private GameSettings settings;
        private ThirdPersonCharacter character;
        private InputAction movementAction;
		private InputAction turnAction;
        private InputAction turnRateAction;

        protected override void Start()
        {
            base.Start();
            settings = GameInstance.Get().GetGameSettings();
        }

        public override void Possess(Pawn inPawn)
        {
            if (virtualCamera is PlayerCamera playerCamera)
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

            playerInput.BindAction("Jump", JumpAction, null, StopJumpAction);
            playerInput.BindAction("Crouch", CrouchAction, null, UnCrouchAction);
            playerInput.BindAction("Sprint", SprintAction, null, StopSprintAction);
            playerInput.BindAction("Zoom", InputEvent.Performed, ZoomAction);
        }
    
        protected override void Update()
        {
            base.Update();
            UpdateTurnInput();
            UpdateMovementInput();

            if (Keyboard.current.mKey.wasPressedThisFrame)
            {
                character.SwitchScaleTest();
            }
        }
    
        private void UpdateTurnInput()
        {
            if (GameMode.Get().GetFrame() <= 5)
            {
                return;
            }

            var value = turnAction.ReadValue<Vector2>();
            var speed = settings.turnSpeed;
            if (Math.IsZero(value))
            {
                value = turnRateAction.ReadValue<Vector2>();
                if (Math.IsZero(value))
                {
                    return;
                }

                speed = settings.turnRateSpeed;
            }
            
            speed *= Time.unscaledDeltaTime;
            if (Math.IsNotZero(value.x))
            {
                virtualCamera.AddYaw(value.x * speed);
            }
    
            if (Math.IsNotZero(value.y))
            {
                virtualCamera.AddPitch(value.y * speed);
            }
        }
        
        private void UpdateMovementInput()
        {
            var inputValue = movementAction.ReadValue<Vector2>();
            var movementValue = new Vector3(inputValue.x, 0, inputValue.y);
            movementValue = movementValue.RelativeTo(virtualCamera.transform, character.GetUp());
            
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
            character.Crouch();
        }

        private void UnCrouchAction(InputAction.CallbackContext context)
        {
            character.UnCrouch();
        }
    
        private void SprintAction(InputAction.CallbackContext context)
        {
            character.Sprint();
        }
        
        private void StopSprintAction(InputAction.CallbackContext context)
        {
            character.StopSprint();
        }

        private void ZoomAction(InputAction.CallbackContext context)
        {
            virtualCamera.OnZoom(context.ReadValue<float>());
        }
    }
}
