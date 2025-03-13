using Framework.Netcode;
using UnityEngine;

namespace Examples.Netcode
{
    public class NetworkTransformPlayer : NetworkBehaviour
    {
        protected NetworkTransform networkTransform;

        protected virtual void Awake()
        {
            networkTransform = GetComponent<NetworkTransform>();
        }
        
        public virtual void Teleport(Vector3 position)
        {
            transform.position = position;
            networkTransform.Teleport();
        }
    }
}