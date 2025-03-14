using Framework.Netcode;
using UnityEngine;

namespace Examples.Netcode
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(NetworkTransform))]
    public class NetworkPlayerControllerPhysics2D : NetworkBehaviour
    {
        public float speed = 30;
        protected Rigidbody2D cachedRigidbody2D;
        protected NetworkTransform networkTransform;

        private void Awake()
        {
            cachedRigidbody2D = GetComponent<Rigidbody2D>();
            networkTransform = GetComponent<NetworkTransform>();
        }

        [Owned(onlyLocalPlayer = true)]
        private void FixedUpdate()
        {
            Move();
        }

        protected virtual void Move()
        {
            var input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
            input = Vector2.ClampMagnitude(input, 1);
            cachedRigidbody2D.velocity = input * speed;
        }
        
        public virtual void Teleport(Vector3 position)
        {
            transform.position = position;
            cachedRigidbody2D.position = position;
            networkTransform.Teleport();
        }
    }
}