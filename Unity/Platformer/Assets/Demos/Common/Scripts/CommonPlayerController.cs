using Platformer.Common;
using Platformer.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Demo
{
    public class CommonPlayerController : PlayerController
    {
        public string moveName = "Move";
        public string jumpName = "Jump";

        private CommonCharacter2D character;
        private InputAction moveAction;
        private InputAction jumpAction;

        protected override void Start()
        {
            base.Start();
            playerCamera.SetCameraConfiner2D(LevelManager.Instance.LevelBounds);
        }

        public override void OnPossess(Pawn inPawn)
        {
            base.OnPossess(inPawn);
            character = inPawn as CommonCharacter2D;
        }

        protected override void SetupInputComponent()
        {
            base.SetupInputComponent();
            moveAction = playerInput.actions[moveName];
            jumpAction = playerInput.actions[jumpName];

            jumpAction.started += OnJumpAction;
            jumpAction.canceled += OnJumpAction;
        }

        private void Update()
        {
            character.movement2D.AddMovement(moveAction.ReadValue<Vector2>().x);
        }

        private void OnJumpAction(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                character.Jump(moveAction.ReadValue<Vector2>().y < -0.2f);
            }
            else if (context.canceled)
            {
                character.JumpStop();
            }
        }
    }
}