using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Platformer.Example.ThirdPerson
{
    public class ThirdPersonSettings : UI
    {
        public ActionRebindUI prefab;
        public Transform content;
        public UnityEvent onClosed = new UnityEvent();

        [SerializeField]
        private InputControlSchemeIndex controlScheme;

        [SerializeField]
        private PlayerInputComponent playerInput;

        private void Start()
        {
            // var playerController = (PlayerController)owner;
            // playerInput = playerController.GetPlayerInputComponent();
            prefab.gameObject.SetActive(false);
            playerInput.BindAction(InputActionMapName.Menu, InputActionName.Back, InputEvent.Pressed, BackAction);

            controlScheme = InputControlSchemeIndex.MouseAndKeyboard;
            CreateInputActions();
        }

        private void CreateInputActions()
        {
            for (var i = 0; i < content.childCount; i++)
            {
                var child = content.GetChild(i);
                Destroy(child.gameObject);
            }
            
            // CreateAction("Movement");
            // CreateAction("Turn");
            // CreateAction("TurnRate");
            CreateAction(InputActionName.Jump);
            CreateAction(InputActionName.Crouch);
            CreateAction(InputActionName.Sprint);
            //CreateAction(InputActionName.Dash);
            CreateAction(InputActionName.Interact);
        }

        private void CreateAction(string actionName)
        {
            var action = playerInput.FindAction(InputActionMapName.Character, actionName);
            if ((int)controlScheme >= action.bindings.Count)
            {
                return;
            }

            var bindingIndex = (int)controlScheme;

            // var asset = action.actionMap.asset;
            // for (var i = 0; i < action.bindings.Count; i++)
            // {
            //     var binding = action.bindings[i];
            //     var group = binding.groups.Split(InputBinding.Separator)[0];
            //     var controlSchemes = asset.controlSchemes.FirstOrDefault(c => c.bindingGroup == group).name;
            //
            //     if (controlScheme == ControlScheme.MouseAndKeyboard)
            //     {
            //         if (controlSchemes == "Keyboard")
            //         {
            //             bindingIndex = i;
            //             break;
            //         }
            //     }
            //     else
            //     {
            //         if (controlSchemes == "Gamepad")
            //         {
            //             binding.ToDisplayString(out var deviceLayoutName, out _);
            //             if (controlScheme == ControlScheme.PS4 && InputSystem.IsFirstLayoutBasedOnSecond(deviceLayoutName, "DualShockGamepad"))
            //             {
            //                 bindingIndex = i;
            //                 break;
            //             }
            //
            //             if (controlScheme == ControlScheme.XBox && InputSystem.IsFirstLayoutBasedOnSecond(deviceLayoutName, "Gamepad"))
            //             {
            //                 bindingIndex = i;
            //                 break;
            //             }
            //         }
            //     }
            // }
            
            var actionUI = Instantiate(prefab, content);
            actionUI.gameObject.SetActive(true);
            actionUI.Init(actionName, action, bindingIndex);
        }

        private void BackAction(InputAction.CallbackContext context)
        {
            Close();
        }

        private void Close()
        {
            playerInput.SaveBindingOverrides();

            onClosed.Invoke();
            Destroy(gameObject);
        }

        public void PreControlScheme()
        {
            var index = (int)controlScheme - 1;
            if (index < 0)
            {
                index = (int)InputControlSchemeIndex.End - 1;
            }

            controlScheme = (InputControlSchemeIndex)index;
            CreateInputActions();
        }

        public void NextControlScheme()
        { 
            var index = (int)controlScheme + 1;
            if (index >= (int)InputControlSchemeIndex.End)
            {
                index = (int)InputControlSchemeIndex.MouseAndKeyboard;
            }

            controlScheme = (InputControlSchemeIndex)index;
            CreateInputActions();
        }
    }
}