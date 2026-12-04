using UnityEngine;
using UnityEngine.InputSystem;

namespace Examples
{
    public class CameraRoam : MonoBehaviour
    {
        public float moveSpeed = 10f;
        public float lookSpeed = 2f;
        public float minPitch = -89f;
        public float maxPitch = 89f;

        private Transform cachedTransform;
        private float yaw;
        private float pitch;

        private void Awake()
        {
            cachedTransform = transform;
            var euler = cachedTransform.eulerAngles;
            yaw = euler.y;
            pitch = euler.x;
            if (pitch > 180f)
            {
                pitch -= 360f;
            }
        }

        private void Update()
        {
            if (!ExampleInput.LeftMouseHeld)
            {
                return;
            }
            
            Look();
            Move();
        }

        private void Look()
        {
            // 旧 InputManager 的 Mouse X/Y sensitivity 为 0.1，这里用 delta 还原同样手感
            var mouseDelta = ExampleInput.MouseDelta * 0.1f;
            yaw += mouseDelta.x * lookSpeed;
            pitch -= mouseDelta.y * lookSpeed;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            cachedTransform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }

        private void Move()
        {
            var input = Vector3.zero;
            if (ExampleInput.KeyHeld(Key.A))
            {
                input.x -= 1f;
            }

            if (ExampleInput.KeyHeld(Key.D))
            {
                input.x += 1f;
            }

            if (ExampleInput.KeyHeld(Key.W))
            {
                input.z += 1f;
            }

            if (ExampleInput.KeyHeld(Key.S))
            {
                input.z -= 1f;
            }

            var vertical = 0f;
            if (ExampleInput.KeyHeld(Key.Q))
            {
                vertical += 1f;
            }

            if (ExampleInput.KeyHeld(Key.E))
            {
                vertical -= 1f;
            }

            if (input.sqrMagnitude < 0.0001f && Mathf.Abs(vertical) < 0.0001f)
            {
                return;
            }

            input = Vector3.ClampMagnitude(input, 1f);
            var direction = cachedTransform.right * input.x + cachedTransform.forward * input.z + Vector3.up * vertical;
            direction = Vector3.ClampMagnitude(direction, 1f);
            cachedTransform.position += direction * (moveSpeed * Time.deltaTime);
        }
    }
}
