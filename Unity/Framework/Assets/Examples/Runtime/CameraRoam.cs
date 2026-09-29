using UnityEngine;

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
            if (!Input.GetMouseButton(0))
            {
                return;
            }
            
            Look();
            Move();
        }

        private void Look()
        {
            yaw += Input.GetAxis("Mouse X") * lookSpeed;
            pitch -= Input.GetAxis("Mouse Y") * lookSpeed;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            cachedTransform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }

        private void Move()
        {
            var input = Vector3.zero;
            if (Input.GetKey(KeyCode.A))
            {
                input.x -= 1f;
            }

            if (Input.GetKey(KeyCode.D))
            {
                input.x += 1f;
            }

            if (Input.GetKey(KeyCode.W))
            {
                input.z += 1f;
            }

            if (Input.GetKey(KeyCode.S))
            {
                input.z -= 1f;
            }

            var vertical = 0f;
            if (Input.GetKey(KeyCode.Q))
            {
                vertical += 1f;
            }

            if (Input.GetKey(KeyCode.E))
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
