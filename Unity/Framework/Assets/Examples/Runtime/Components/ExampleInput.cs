using UnityEngine;
using UnityEngine.InputSystem;

namespace Examples
{
    /// <summary>
    /// Examples 共用的 Input System 设备读取工具。
    /// 不依赖 .inputactions 资源，仅用于把旧 Input.GetAxis / GetKey 示例迁到新输入系统。
    /// </summary>
    public static class ExampleInput
    {
        public static float Horizontal
        {
            get
            {
                var keyboard = Keyboard.current;
                if (keyboard == null)
                    return 0f;

                var value = 0f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                    value += 1f;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                    value -= 1f;
                return value;
            }
        }

        public static float Vertical
        {
            get
            {
                var keyboard = Keyboard.current;
                if (keyboard == null)
                    return 0f;

                var value = 0f;
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
                    value += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
                    value -= 1f;
                return value;
            }
        }

        public static Vector2 MousePosition =>
            Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;

        public static Vector2 MouseDelta =>
            Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero;

        public static bool LeftMousePressed =>
            Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

        public static bool LeftMouseHeld =>
            Mouse.current != null && Mouse.current.leftButton.isPressed;

        public static bool RightMousePressed =>
            Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;

        public static bool KeyPressed(Key key) =>
            Keyboard.current != null && Keyboard.current[key].wasPressedThisFrame;

        public static bool KeyHeld(Key key) =>
            Keyboard.current != null && Keyboard.current[key].isPressed;

        public static bool KeyReleased(Key key) =>
            Keyboard.current != null && Keyboard.current[key].wasReleasedThisFrame;
    }
}
