// using System;
// using UnityEngine;
// using UnityEngine.InputSystem;
//
// namespace Platformer.Gameplay
// {
//     [RequireComponent(typeof(PlayerInput))]
//     public class InputComponent : MonoBehaviour
//     {
//         private PlayerInput playerInput;
//
//         private void Awake()
//         {
//             playerInput = GetComponent<PlayerInput>();
//         }
//
//         public void BindAction(string actionName, InputEventType actionType, Action action)
//         {
//             var inputAction = playerInput.actions[actionName];
//             if (actionType == InputEventType.Pressed)
//             {
//                 inputAction.started += _ => action();
//             }
//             else if (actionType == InputEventType.Perform)
//             {
//                 inputAction.performed += _ => action();
//             }
//             else if (actionType == InputEventType.Released)
//             {
//                 inputAction.canceled += _ => action();
//             }
//         }
//
//         public T GetAxisValue<T>(string actionName) where T : struct
//         {
//             return playerInput.actions[actionName].ReadValue<T>();
//         }
//     }
// }