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
        // 与旧 InputManager.asset 中 Horizontal/Vertical 的参数一致
        private const float KeyboardSensitivity = 3f;
        private const float KeyboardGravity = 3f;
        private const float KeyboardDead = 0.001f;
        private const float StickDead = 0.19f;
        private const float MaxStepTime = 0.5f;

        private static Vector2 keyboardAxis; // 键盘部分的平滑值
        private static int lastStepFrame = -1;
        private static float lastStepTime;

        /// <summary>等同旧的 Input.GetAxis：键盘带爬升/回落，再叠加手柄左摇杆。</summary>
        public static float Horizontal => MoveAxis.x;

        public static float Vertical => MoveAxis.y;

        /// <summary>等同旧的 Input.GetAxisRaw：键盘瞬时 ±1，叠加手柄左摇杆原始值。</summary>
        public static float HorizontalRaw => MoveAxisRaw.x;

        public static float VerticalRaw => MoveAxisRaw.y;

        public static Vector2 MoveAxis
        {
            get
            {
                if (lastStepFrame != Time.frameCount)
                {
                    // 用真实时间差而不是 Time.deltaTime：有的调用点在 FixedUpdate 里，那里拿到的是 fixedDeltaTime
                    var now = Time.realtimeSinceStartup;
                    var deltaTime = lastStepFrame < 0 ? 0f : Mathf.Min(now - lastStepTime, MaxStepTime) * Time.timeScale;
                    lastStepFrame = Time.frameCount;
                    lastStepTime = now;
                    keyboardAxis = Smooth(keyboardAxis, ReadKeyboard(), deltaTime);
                }

                return ClampAxis(keyboardAxis + ReadStick(false));
            }
        }

        public static Vector2 MoveAxisRaw => ClampAxis(ReadKeyboard() + ReadStick(true));

        private static Vector2 ReadKeyboard()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return Vector2.zero;
            }

            var value = Vector2.zero;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                value.x += 1f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                value.x -= 1f;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
                value.y += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
                value.y -= 1f;
            return value;
        }

        private static Vector2 ReadStick(bool raw)
        {
            var gamepad = Gamepad.current;
            if (gamepad == null)
            {
                return Vector2.zero;
            }

            var value = gamepad.leftStick.ReadValue();
            if (!raw)
            {
                // 旧轴只做阈值截断，不重新映射
                value.x = Mathf.Abs(value.x) < StickDead ? 0f : value.x;
                value.y = Mathf.Abs(value.y) < StickDead ? 0f : value.y;
            }

            return value;
        }

        /// <summary>复刻旧 Input Manager 的键轴：按住时按 sensitivity 爬升，松开后按 gravity 回落，反向按键时先归零。</summary>
        private static Vector2 Smooth(Vector2 current, Vector2 target, float deltaTime)
        {
            if (deltaTime <= 0f)
            {
                return current;
            }

            return new Vector2(
                SmoothAxis(current.x, target.x, deltaTime),
                SmoothAxis(current.y, target.y, deltaTime));
        }

        private static float SmoothAxis(float current, float target, float deltaTime)
        {
            if (target != 0f)
            {
                if (current != 0f && Mathf.Sign(target) != Mathf.Sign(current))
                {
                    current = 0f;
                }

                current = Mathf.MoveTowards(current, target, KeyboardSensitivity * deltaTime);
            }
            else
            {
                current = Mathf.MoveTowards(current, 0f, KeyboardGravity * deltaTime);
            }

            return Mathf.Abs(current) < KeyboardDead ? 0f : current;
        }

        private static Vector2 ClampAxis(Vector2 value)
        {
            return new Vector2(Mathf.Clamp(value.x, -1f, 1f), Mathf.Clamp(value.y, -1f, 1f));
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
