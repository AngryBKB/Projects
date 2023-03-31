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
            if (action == null)
            {
                return null;
            }
            
            if (enableAction)
            {
                action.Enable();
            }
            
            return action;
        }
        
        public InputAction FindAction(string actionMap, string actionName, bool enableAction = true)
        {
            var map = actionAsset.FindActionMap(actionMap);
            if (map == null)
            {
                return null;
            }

            if (enableAction)
            {
                map.Enable();
            }

            var action = map.FindAction(actionName);
            if (action == null)
            {
                return null;
            }
            
            if (enableAction)
            {
                action.Enable();
            }
            
            return action;
        }
    
        public void BindAction(string actionName, InputEvent inputEvent, Action<InputAction.CallbackContext> action)
        {
            var inputAction = FindAction(actionName);
            BindAction(inputAction, inputEvent, action);
        }
        
        public void BindAction(string actionMap, string actionName, InputEvent inputEvent, Action<InputAction.CallbackContext> action)
        {
            var inputMap = actionAsset.FindActionMap(actionMap);
            if (inputMap == null)
            {
                return;
            }
            
            inputMap.Enable();
            var inputAction = inputMap.FindAction(actionName);
            BindAction(inputAction, inputEvent, action);
        }

        public void BindAction(string actionName, Action<InputAction.CallbackContext> action)
        {
            BindAction(actionName, action, action, action);
        }

        public void BindAction(string actionName, Action<InputAction.CallbackContext> pressedAction, Action<InputAction.CallbackContext> performedAction, Action<InputAction.CallbackContext> releasedAction)
        {
            var inputAction = FindAction(actionName);
            if (pressedAction != null)
            {
                BindAction(inputAction, InputEvent.Pressed, pressedAction);
            }
            
            if (performedAction != null)
            {
                BindAction(inputAction, InputEvent.Performed, performedAction);
            }
            
            if (releasedAction != null)
            {
                BindAction(inputAction, InputEvent.Released, releasedAction);
            }
        }

        public static void BindAction(InputAction inputAction, InputEvent inputEvent, Action<InputAction.CallbackContext> action)
        {
            if (inputAction == null)
            {
                return;
            }
            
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
