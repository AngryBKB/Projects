using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Platformer
{
    public class PlayerInputComponent : MonoBehaviour
    {
        [SerializeField]
        private InputActionAsset actionAsset;
    
        public InputAction FindAction(string actionName, bool enableAction = true)
        {
            var action = actionAsset.FindAction(actionName);
            if (enableAction)
            {
                action.Enable();
            }
            
            return action;
        }
    
        public void BindAction(string actionName, InputEvent inputEvent, Action<InputAction.CallbackContext> action)
        {
            var inputAction = actionAsset.FindAction(actionName);
            inputAction.Enable();
            switch (inputEvent)
            {
                case InputEvent.Pressed:
                    inputAction.started += action;
                    break;
                case InputEvent.Released:
                    inputAction.canceled += action;
                    break;
                case InputEvent.Performed:
                    inputAction.performed += action;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(inputEvent), inputEvent, null);
            }
        }
    }
}
