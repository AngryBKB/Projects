using UnityEngine;
using UnityEngine.InputSystem;

namespace Platformer.Gameplay
{
    [RequireComponent(typeof(PlayerInput))]
    [RequireComponent(typeof(PlayerCamera))]
    public class PlayerController : Controller
    {
        protected PlayerInput playerInput;
        protected PlayerCamera playerCamera;

        protected override void Awake()
        {
            base.Awake();
            playerInput = GetComponent<PlayerInput>();
            playerCamera = GetComponent<PlayerCamera>();
            SetupInputComponent();
        }

        protected override void Start()
        {
            base.Start();
            playerCamera.FollowTarget(pawn.cameraTarget);
        }

        protected virtual void SetupInputComponent()
        {
            
        }
    }
}   