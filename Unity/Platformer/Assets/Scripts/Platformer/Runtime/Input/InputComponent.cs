using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Platformer
{
    public class InputComponent : MonoBehaviour
    {
        [SerializeField]
        protected InputActionAsset actionAsset;

        public InputAction FindAction(string actionMap, string actionName)
        {
            var map = actionAsset.FindActionMap(actionMap);
            var action = map?.FindAction(actionName);
            return action;
        }

        public void BindAction(string actionMap, string actionName, InputEvent inputEvent, Action<InputAction.CallbackContext> action)
        {
            var inputMap = actionAsset.FindActionMap(actionMap);
            if (inputMap == null)
            {
                return;
            }
            
            var inputAction = inputMap.FindAction(actionName);
            BindAction(inputAction, inputEvent, action);
        }

        public void BindAction(string actionMap, string actionName, Action<InputAction.CallbackContext> action)
        {
            BindAction(actionMap, actionName, action, action, action);
        }
        
        public void BindAction(string actionMap, string actionName, Action<InputAction.CallbackContext> pressedAction, Action<InputAction.CallbackContext> performedAction, Action<InputAction.CallbackContext> releasedAction)
        {
            var inputAction = FindAction(actionMap, actionName);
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
        
        public void RemoveAction(string actionMap, string actionName, InputEvent inputEvent, Action<InputAction.CallbackContext> action)
        {
            var inputMap = actionAsset.FindActionMap(actionMap);
            if (inputMap == null)
            {
                return;
            }
            
            var inputAction = inputMap.FindAction(actionName);
            RemoveAction(inputAction, inputEvent, action);
        }
        
        public void RemoveAction(string actionMap, string actionName, Action<InputAction.CallbackContext> action)
        {
            RemoveAction(actionMap, actionName, action, action, action);
        }

        public void RemoveAction(string actionMap, string actionName, Action<InputAction.CallbackContext> pressedAction, Action<InputAction.CallbackContext> performedAction, Action<InputAction.CallbackContext> releasedAction)
        {
            var inputAction = FindAction(actionMap, actionName);
            if (pressedAction != null)
            {
                RemoveAction(inputAction, InputEvent.Pressed, pressedAction);
            }
            
            if (performedAction != null)
            {
                RemoveAction(inputAction, InputEvent.Performed, performedAction);
            }
            
            if (releasedAction != null)
            {
                RemoveAction(inputAction, InputEvent.Released, releasedAction);
            }
        }
        
        public static void RemoveAction(InputAction inputAction, InputEvent inputEvent, Action<InputAction.CallbackContext> action)
        {
            if (inputAction == null)
            {
                return;
            }
            
            switch (inputEvent)
            {
                case InputEvent.Pressed:
                    inputAction.started -= action;
                    break;
                case InputEvent.Released:
                    inputAction.canceled -= action;
                    break;
                case InputEvent.Performed:
                    inputAction.performed -= action;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(inputEvent), inputEvent, null);
            }
        }

        public void LoadBindingOverridesFromJson(string json)
        {
            if (!string.IsNullOrEmpty(json))
            {
                actionAsset.LoadBindingOverridesFromJson(json);
            }
        }
        
        public string SaveBindingOverridesAsJson()
        {
            return actionAsset.SaveBindingOverridesAsJson();
        }

        public void Enable()
        {
            actionAsset.Enable();
        }

        public void Disable()
        {
            actionAsset.Disable();
        }

        public void EnableMap(string actionMap)
        {
            var map = actionAsset.FindActionMap(actionMap);
            map?.Enable();
        }
        
        public void DisableMap(string actionMap)
        {
            var map = actionAsset.FindActionMap(actionMap);
            map?.Disable();
        }
        
        // public InputAction FindAction(string actionName, bool enableAction = true)
        // {
        //     var action = actionAsset.FindAction(actionName);
        //     if (action == null)
        //     {
        //         return null;
        //     }
        //     
        //     return action;
        // }
        //
        // public void BindAction(string actionName, InputEvent inputEvent, Action<InputAction.CallbackContext> action)
        // {
        //     var inputAction = FindAction(actionName);
        //     BindAction(inputAction, inputEvent, action);
        // }
        //
        // public void BindAction(string actionName, Action<InputAction.CallbackContext> action)
        // {
        //     BindAction(actionName, action, action, action);
        // }
        //
        // public void BindAction(string actionName, Action<InputAction.CallbackContext> pressedAction, Action<InputAction.CallbackContext> performedAction, Action<InputAction.CallbackContext> releasedAction)
        // {
        //     var inputAction = FindAction(actionName);
        //     if (pressedAction != null)
        //     {
        //         BindAction(inputAction, InputEvent.Pressed, pressedAction);
        //     }
        //     
        //     if (performedAction != null)
        //     {
        //         BindAction(inputAction, InputEvent.Performed, performedAction);
        //     }
        //     
        //     if (releasedAction != null)
        //     {
        //         BindAction(inputAction, InputEvent.Released, releasedAction);
        //     }
        // }
    }
}