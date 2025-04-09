using System;
using UnityEngine;

namespace Examples
{
    public class PlayerController : MonoBehaviour
    {
        public float speed = 5f;
        public float rotateSpeed = 360f;
        
        protected Transform cachedTransform;
        private Quaternion currentRotation = Quaternion.identity;
        private Quaternion targetRotation = Quaternion.identity;
        public event Action onDrawGizmos;

        private void Awake()
        {
            cachedTransform = transform;
            currentRotation = cachedTransform.rotation;
        }

        protected virtual void Update()
        {
            Move();
        }

        protected virtual void Move()
        {
            var input = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
            input = Vector3.ClampMagnitude(input, 1);
            var position = cachedTransform.position + input * (speed * Time.deltaTime);

            if (Vector3.SqrMagnitude(input) > 0)
            {
                targetRotation = Quaternion.LookRotation(input, Vector3.up);
            }

            currentRotation = Quaternion.RotateTowards(currentRotation, targetRotation, rotateSpeed * Time.deltaTime);

            cachedTransform.SetPositionAndRotation(position, currentRotation);
        }

        public Bounds2D GetBounds()
        {
            return new Bounds2D(cachedTransform.position, new Vector2(10, 10));
        }

        private void OnDrawGizmos()
        {
            if (!Application.isPlaying)
            {
                return;
            }
            
            if (onDrawGizmos != null)
            {
                onDrawGizmos();
            }
            
            DebugHelper.DrawBounds(GetBounds());
        }
    }
}