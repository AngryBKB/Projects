using System;
using UnityEngine;

namespace Examples
{
    public class PlayerController : MonoBehaviour
    {
        public float speed = 5f;
        
        private Transform cachedTransform;
        public event Action onDrawGizmos;

        private void Awake()
        {
            cachedTransform = transform;
        }

        public void Update()
        {
            var move = Vector2.zero;
            if (Input.GetKey(KeyCode.A))
            {
                move.x -= 1;
            }

            if (Input.GetKey(KeyCode.D))
            {
                move.x += 1;
            }

            if (Input.GetKey(KeyCode.W))
            {
                move.y += 1;
            }

            if (Input.GetKey(KeyCode.S))
            {
                move.y -= 1;
            }

            cachedTransform.position += (Vector3) move * (speed * Time.deltaTime);
        }

        public Bounds2D GetBounds()
        {
            return new Bounds2D(cachedTransform.position, new Vector2(10, 10));
        }

        private void OnDrawGizmos()
        {
            if (onDrawGizmos != null)
            {
                onDrawGizmos();
            }
            
            DebugHelper.DrawBounds(GetBounds());
        }
    }
}