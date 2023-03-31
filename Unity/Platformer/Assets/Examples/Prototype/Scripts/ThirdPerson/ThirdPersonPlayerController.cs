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

            playerInput.BindAction("Movement", MovementAction);
            playerInput.BindAction("Turn", TurnAction);
            playerInput.BindAction("TurnRate", TurnRateAction);
            playerInput.BindAction("Jump", JumpAction);
            playerInput.BindAction("Crouch", CrouchAction);
            playerInput.BindAction("Sprint", SprintAction);
            playerInput.BindAction("Interact", InteractAction);
            playerInput.BindAction("Zoom", InputEvent.Performed, ZoomAction);
        }
    
        protected override void Update()
        {
            base.Update();
            UpdateTurnInput();
            UpdateMovementInput();
            character.ShowInteraction();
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
            
            if (overrideInput)
            {
                inputValue = overrideInputValue;
            }

            character.SetMovementInput(inputValue.x, 0, inputValue.y);
        }

        private void MovementAction(InputAction.CallbackContext context)
        {
            InteractorAction(InputType.Move, context);
        }

        private void TurnAction(InputAction.CallbackContext context)
        {
            InteractorAction(InputType.Turn, context);
        }

        private void TurnRateAction(InputAction.CallbackContext context)
        {
            InteractorAction(InputType.TurnRate, context);
        }

        private void JumpAction(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                character.Jump();
            }
            else if (context.canceled)
            {
                character.StopJumping();
            }
            
            InteractorAction(InputType.Jump, context);
        }

        private void CrouchAction(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                character.Crouch();
            }
            else if (context.canceled)
            {
                character.UnCrouch();
            }
            
            InteractorAction(InputType.Crouch, context);
        }

        private void SprintAction(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                character.Sprint();
            }
            else if (context.canceled)
            {
                character.StopSprint();
            }
            
            InteractorAction(InputType.Sprint, context);
        }

        private void InteractAction(InputAction.CallbackContext context)
        {
            InteractorAction(InputType.Interact, context);
        }

        private void ZoomAction(InputAction.CallbackContext context)
        {
            virtualCamera.OnZoom(context.ReadValue<float>());
            InteractorAction(InputType.Zoom, context);
        }

        private void InteractorAction(InputType type, InputAction.CallbackContext context)
        {
            var inputContext = new InputContext()
            {
                type = type,
                context = context
            };

            ((IInteractor)character).Action(ref inputContext);
        }
    }
}
