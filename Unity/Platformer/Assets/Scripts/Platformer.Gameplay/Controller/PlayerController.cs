using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Platformer.Gameplay
{
    [RequireComponent(typeof(PlayerInput))]
    public class PlayerController : Controller
    {
        protected PlayerInput playerInput;

        protected override void Awake()
        {
            base.Awake();
            playerInput = GetComponent<PlayerInput>();
            SetupInputComponent();
        }

        protected virtual void SetupInputComponent()
        {
            
        }
    }
}   