using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Platformer.Example.ThirdPerson
{
    public class ThirdPersonPlayerController : PlayerController
    {
        [Header("Characters")]
        [SerializeField]
        private Character[] characters;

        [Header("Test")]
        [SerializeField]
        private bool overrideInput;
    
        [SerializeField]
        private Vector2 overrideInputValue;

        private readonly List<Character> possesedCharacters = new List<Character>();
        protected ThirdPersonCharacter character;
        private InputAction movementAction;
		private InputAction turnAction;
        private InputAction turnRateAction;
        private ThirdPersonUI ui;
        
        protected override void Awake()
        {
            base.Awake();
            OnCameraChange(null);
            if (cameraBrain is CameraBrain brain)
            {
                brain.onCameraBlendStartEvent += OnCameraBlendStart;
            }
        }

        protected override void Start()
        {
            base.Start();
            ui = GameMode.Get().GetUISystem().CreateUI<ThirdPersonUI>(this, nameof(ThirdPersonUI));
        }

        public override void Possess(Pawn inPawn)
        {
            if (cameraBase is PlayerCamera playerCamera)
            {
                if (pawn != null)
                {
                    var colliders = pawn.GetComponentsInChildren<Collider>();
                    playerCamera.RemoveIgnoreColliders(colliders);
                }

                if (inPawn != null)
                {
                    var colliders = inPawn.GetComponentsInChildren<Collider>();
                    playerCamera.AddIgnoreColliders(colliders);
                }
            }

            base.Possess(inPawn);
            character = (ThirdPersonCharacter)inPawn;
            if (!possesedCharacters.Contains(character))
            {
                possesedCharacters.Add(character);
            }
        }

        protected override void SetupInputComponent()
        {
            base.SetupInputComponent();
            movementAction = playerInput.FindAction("Character", "Movement");
            turnAction = playerInput.FindAction("Character", "Turn");
            turnRateAction = playerInput.FindAction("Character", "TurnRate");

            playerInput.BindAction("Character", "Movement", MovementAction);
            playerInput.BindAction("Character", "Turn", TurnAction);
            playerInput.BindAction("Character", "TurnRate", TurnRateAction);
            playerInput.BindAction("Character", "Jump", JumpAction);
            playerInput.BindAction("Character", "Crouch", CrouchAction);
            playerInput.BindAction("Character", "Sprint", SprintAction);
            playerInput.BindAction("Character", "Dash", DashAction);
            playerInput.BindAction("Character", "Interact", InteractAction);
            playerInput.BindAction("Character", "Zoom", InputEvent.Performed, ZoomAction);
            playerInput.BindAction("Character", "Menu", InputEvent.Pressed, MenuAction);
            
            playerInput.EnableMap("Character");
            playerInput.DisableMap("Menu");
        }
        
        private void OnCameraBlendStart(ICamera outCamera, ICamera inCamera)
        {
            var prevGameCamera = cameraBase;
            cameraBase = inCamera as CameraBase;
            OnCameraChange(prevGameCamera);
        }

        protected virtual void OnCameraChange(CameraBase prevCameraBase)
        {
            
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
            
            if (Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                SwitchCharacter(0);
            }
            
            if (Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                SwitchCharacter(1);
            }
            
            if (Keyboard.current.digit3Key.wasPressedThisFrame)
            {
                SwitchCharacter(2);
            }
        }

        private void SwitchCharacter(int index)
        {
            var c = GetCharacter(index);
            if (c != null && c != pawn)
            {
                if (pawn != null)
                {
                    c.SetPositionAndRotationImmediate(pawn.GetPosition(), pawn.GetRotation());
                    pawn.SetActive(false);
                }
                
                c.SetActive(true);
                Possess(c);
            }
        }
        
        public Character GetCharacter(int index)
        {
            if (index >= 0)
            {
                if (index < possesedCharacters.Count)
                {
                    return possesedCharacters[index];
                }

                index -= 1;
                if (index >= 0 && index < characters.Length)
                {
                    return GameHelper.Instantiate(characters[index]);
                }
            }

            return null;
        }
        
        protected override void OnPauseEvent(bool pause)
        {
            base.OnPauseEvent(pause);
            if (pause)
            {
                playerInput.DisableMap("Character");
            }
            else
            {
                playerInput.EnableMap("Character");
            }
        }

        private void UpdateTurnInput()
        {
            if (GameMode.Get().GetGameState().GetTime() <= 1)
            {
                return;
            }
            
#if UNITY_STANDALONE_WIN
            var value = turnAction.ReadValue<Vector2>();
            if (Math.IsNotZero(value.x))
            {
                cameraTarget.AddYaw(value.x * Time.unscaledDeltaTime);
            }
    
            if (Math.IsNotZero(value.y))
            {
               cameraTarget.AddPitch(value.y * Time.unscaledDeltaTime);
            }
#endif

            value = turnRateAction.ReadValue<Vector2>();
            if (Math.IsNotZero(value.x))
            {
                cameraTarget.AddYawRate(value.x * Time.unscaledDeltaTime);
            }

            if (Math.IsNotZero(value.y))
            {
                cameraTarget.AddPitchRate(value.y * Time.unscaledDeltaTime);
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
            InteractAction(InputType.Move, context);
        }

        private void TurnAction(InputAction.CallbackContext context)
        {
            InteractAction(InputType.Turn, context);
        }

        private void TurnRateAction(InputAction.CallbackContext context)
        {
            InteractAction(InputType.TurnRate, context);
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
            
            InteractAction(InputType.Jump, context);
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
            
            InteractAction(InputType.Crouch, context);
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
            
            InteractAction(InputType.Sprint, context);
        }

        private void DashAction(InputAction.CallbackContext context)
        {
            ((ThirdPersonCharacterMovement)character.GetCharacterMovement()).DoDash(20);
            InteractAction(InputType.Dash, context);
        }

        private void InteractAction(InputAction.CallbackContext context)
        {
            InteractAction(InputType.Interact, context);
        }

        private void ZoomAction(InputAction.CallbackContext context)
        {
            cameraBase.OnZoom(context.ReadValue<float>());
            InteractAction(InputType.Zoom, context);
        }

        private void MenuAction(InputAction.CallbackContext context)
        {
            GameMode.Get().Pause();
            ui.ShowMenu();
        }

        private void InteractAction(InputType type, InputAction.CallbackContext context)
        {
            var inputContext = new InputContext()
            {
                type = type,
                context = context
            };

            ((IInteractor)character).Action(ref inputContext);
        }

        protected override void OnDestroy()
        {
            if (cameraBrain is CameraBrain brain)
            {
                brain.onCameraBlendStartEvent -= OnCameraBlendStart;
            }
            
            playerInput.RemoveAction("Character", "Movement", MovementAction);
            playerInput.RemoveAction("Character", "Turn", TurnAction);
            playerInput.RemoveAction("Character", "TurnRate", TurnRateAction);
            playerInput.RemoveAction("Character", "Jump", JumpAction);
            playerInput.RemoveAction("Character", "Crouch", CrouchAction);
            playerInput.RemoveAction("Character", "Sprint", SprintAction);
            playerInput.RemoveAction("Character", "Dash", DashAction);
            playerInput.RemoveAction("Character", "Interact", InteractAction);
            playerInput.RemoveAction("Character", "Zoom", InputEvent.Performed, ZoomAction);
            playerInput.RemoveAction("Character", "Menu", InputEvent.Pressed, MenuAction);

            base.OnDestroy();
        }
    }
}
