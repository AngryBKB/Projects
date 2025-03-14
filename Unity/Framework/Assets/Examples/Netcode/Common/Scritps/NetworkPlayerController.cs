using Framework.Netcode;
using UnityEngine;

namespace Examples.Netcode
{
    [RequireComponent(typeof(NetworkTransform))]
    public class NetworkPlayerController : NetworkBehaviour
    {
        public float speed = 5;
        private NetworkTransform networkTransform;

        private void Awake()
        {
            networkTransform = GetComponent<NetworkTransform>();
        }

        [Owned(onlyLocalPlayer = true)]
        protected virtual void Update()
        {
            Move();
        }

        protected virtual void Move()
        {
            var input = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
            input = Vector3.ClampMagnitude(input, 1);
            transform.position += input * (speed * Time.deltaTime);
        }
        
        public virtual void Teleport(Vector3 position)
        {
            transform.position = position;
            networkTransform.Teleport();
        }
    }
}