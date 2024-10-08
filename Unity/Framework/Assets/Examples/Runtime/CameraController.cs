using UnityEngine;

namespace Examples
{
    public class CameraController : MonoBehaviour
    {
        public float moveSpeed = 0.1f;
        public float moveLerpTime = 8f;
        public Vector2 moveLimitX = new Vector2(-200, 200);
        public Vector2 moveLimitZ = new Vector2(-200, 200);
        
        private Transform cachedTransform;
        private Vector3 targetPosition;
        private Vector3 prevMousePosition;
        
        private void Awake()
        {
            cachedTransform = transform;
            targetPosition = cachedTransform.position;
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                prevMousePosition = Input.mousePosition;
            }
            else if (Input.GetMouseButton(0))
            {
                var mousePosition = Input.mousePosition;
                var deltaPosition = (mousePosition - prevMousePosition) * moveSpeed;
                targetPosition.x = Mathf.Clamp(targetPosition.x - deltaPosition.x, moveLimitX.x, moveLimitX.y);
                targetPosition.z = Mathf.Clamp(targetPosition.z - deltaPosition.y, moveLimitZ.x, moveLimitZ.y);

                prevMousePosition = mousePosition;
            }

            cachedTransform.position = Vector3.Lerp(cachedTransform.position, targetPosition, moveLerpTime * Time.deltaTime);
        }
    }
}