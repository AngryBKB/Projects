using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Platformer.Example.ThirdPerson
{
    public class ActionRebindUI : MonoBehaviour
    {
        public Text nameText;
        public Text inputText;

        //private string inputActionName;
        private InputAction inputAction;
        private int bindingIndex;

        public void Init(string actionName, InputAction action, int index)
        {
            //inputActionName = actionName;
            inputAction = action;
            bindingIndex = index;

            nameText.text = actionName;
            UpdateUI();
        }

        private void UpdateUI()
        {
            var displayString = inputAction.GetBindingDisplayString(bindingIndex, out var deviceLayoutName, out var controlPath);
            inputText.text = displayString;
        }

        public void Rebinding()
        {
            var operation = inputAction.PerformInteractiveRebinding(bindingIndex);
            operation.WithControlsExcluding("Mouse");
            operation.OnCancel(o =>
            {
                operation.Dispose();
                UpdateUI();
            });

            operation.OnComplete(o =>
            {
                operation.Dispose();
                UpdateUI();
            });

            operation.Start();
        }

        public void ResetToDefault()
        {
            inputAction.RemoveBindingOverride(bindingIndex);
            UpdateUI();
        }
    }
}