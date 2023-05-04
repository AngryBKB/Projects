using UnityEngine.InputSystem;

namespace Platformer
{
    public struct InputContext
    {
        public InputType type;
        public InputAction.CallbackContext context;
        public bool isUsed;

        public void Use()
        {
            isUsed = true;
        }
    }
}