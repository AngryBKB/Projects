using System.Collections.Generic;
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
        
        private InputControlSchemeIndex controlScheme;
        private PlayerInputComponent playerInput;

        private readonly List<ActionRebindUI> rebindUis = new List<ActionRebindUI>();

        private void Start()
        {
            var playerController = (PlayerController)owner;
            playerInput = playerController.GetPlayerInputComponent();
            playerInput.BindAction(InputActionMapName.Menu, InputActionName.Back, InputEvent.Pressed, BackAction);

            controlScheme = InputControlSchemeIndex.MouseAndKeyboard;
            CreateInputActions();

            prefab.gameObject.SetActive(false);
        }

        private void CreateInputActions()
        {
            foreach (var ui in rebindUis)
            {
                Destroy(ui.gameObject);
            }
            
            CreateAction(InputActionName.Jump);
            CreateAction(InputActionName.Crouch);
            CreateAction(InputActionName.Sprint);
            //CreateAction(InputActionName.Dash);
            CreateAction(InputActionName.Interact);
        }

        private void CreateAction(string actionName)
        {
            var action = playerInput.FindAction(InputActionMapName.Character, actionName);

            var bindingIndex = (int)controlScheme;
            if (bindingIndex >= action.bindings.Count)
            {
                return;
            }

            var actionUI = Instantiate(prefab, content);
            actionUI.gameObject.SetActive(true);
            actionUI.Init(actionName, action, bindingIndex);

            rebindUis.Add(actionUI);
        }

        private void BackAction(InputAction.CallbackContext context)
        {
            Back();
        }

        public void Back()
        {
            foreach (var rebindUi in rebindUis)
            {
                if (rebindUi.CancelRebinding())
                {
                    return;
                }
            }
            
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