using Framework.Netcode;
using UnityEngine;

namespace Examples.Netcode
{
    public class NetworkTransformPlayer : NetworkBehaviour
    {
        private NetworkTransform networkTransform;

        protected virtual void Awake()
        {
            networkTransform = GetComponent<NetworkTransform>();
        }
        
        [TargetRpc]
        public void Teleport(Vector3 position)
        {
            transform.position = position;
            networkTransform.Teleport();
        }
    }
}