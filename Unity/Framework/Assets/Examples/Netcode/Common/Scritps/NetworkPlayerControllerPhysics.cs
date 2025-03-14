using Framework.Netcode;
using UnityEngine;

namespace Examples.Netcode
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(NetworkTransform))]
    public class NetworkPlayerControllerPhysics : NetworkBehaviour
    {
        public float speed = 5;
        private Rigidbody cachedRigidbody;
        private NetworkTransform networkTransform;

        private void Awake()
        {
            cachedRigidbody = GetComponent<Rigidbody>();
            networkTransform = GetComponent<NetworkTransform>();
        }

        [Owned(onlyLocalPlayer = true)]
        private void FixedUpdate()
        {
            Move();
        }

        private void Move()
        {
            var input = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
            input = Vector3.ClampMagnitude(input, 1);
            cachedRigidbody.velocity = input * speed;
        }

        public virtual void Teleport(Vector3 position)
        {
            transform.position = position;
            cachedRigidbody.position = position;
            networkTransform.Teleport();
        }
    }
}