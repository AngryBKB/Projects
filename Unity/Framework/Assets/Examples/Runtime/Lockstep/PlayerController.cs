using UnityEngine;

namespace Examples
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField]
        private float moveSpeed = 5;

        [SerializeField]
        private float rotateSpeed = 180;

        private Transform cachedTransform;
        private Rigidbody cachedrigidbody;

        private void Awake()
        {
            cachedTransform = transform;
            cachedrigidbody = GetComponent<Rigidbody>();
        }

        public void Move(Vector2 input, float deltaTime)
        {
            var input3 = new Vector3(input.x, 0, input.y);
            input3 = Vector3.ClampMagnitude(input3, 1);
            var position = cachedTransform.position + input3 * (moveSpeed * deltaTime);
            //cachedTransform.position = position;
            cachedrigidbody.MovePosition(position);

            if (input3.sqrMagnitude > 0)
            {
                var rotation = Quaternion.LookRotation(input3, Vector3.up);
                rotation = Quaternion.RotateTowards(cachedTransform.rotation, rotation, rotateSpeed * deltaTime);
                //cachedTransform.rotation = rotation;
                cachedrigidbody.MoveRotation(rotation);
            }
        }
    }
}