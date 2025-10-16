using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Platformer.Example.ThirdPerson
{
    public class ActionRebindUI : MonoBehaviour
    {
        public Text nameText;
        public Text inputText;

        private InputAction inputAction;
        private int bindingIndex;
        private InputActionRebindingExtensions.RebindingOperation rebindingOperation;

        public void Init(string actionName, InputAction action, int index)
        {
            inputAction = action;
            bindingIndex = index;

            nameText.text = actionName;
            UpdateUI();
        }

        private void UpdateUI()
        {
            if (rebindingOperation != null)
            {
                inputText.text = "Waiting input...";
            }
            else
            {
                var displayString = inputAction.GetBindingDisplayString(bindingIndex, out _, out _);
                inputText.text = displayString;
            }
        }

        public void Rebinding()
        {
            CleanupRebindingOperation();
            rebindingOperation = inputAction.PerformInteractiveRebinding(bindingIndex);
            rebindingOperation.WithControlsExcluding("Mouse");
            rebindingOperation.WithControlsExcluding("&lt;Keyboard&gt;/escape");
            rebindingOperation.OnCancel(_ =>
            {
                CleanupRebindingOperation();
                UpdateUI();
            });

            rebindingOperation.OnComplete(_ =>
            {
                CleanupRebindingOperation();
                UpdateUI();
            });

            rebindingOperation.Start();
            UpdateUI();
        }

        private void CleanupRebindingOperation()
        {
            if (rebindingOperation != null)
            {
                rebindingOperation.Dispose();
                rebindingOperation = null;
            }
        }

        public void ResetToDefault()
        {
            inputAction.RemoveBindingOverride(bindingIndex);
            UpdateUI();
        }

        public bool CancelRebinding()
        {
            if (rebindingOperation != null)
            {
                rebindingOperation.Cancel();
                return true;
            }

            return false;
        }
    }
}