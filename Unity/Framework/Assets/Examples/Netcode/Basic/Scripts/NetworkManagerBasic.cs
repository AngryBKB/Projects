using Framework.Netcode;
using UnityEngine;

namespace Examples.Netcode.Basic
{
    public class NetworkManagerBasic : NetworkManager
    {
        [Space]
        public Transform[] positions;

        public NetworkObject[] networkObjects;
        
        protected override void OnServerCreatePlayerForConnection(NetworkConnectionToClient connection, NetworkObject networkObject)
        {
            var position = GetRandomPosition();
            if (position != null)
            {
                networkObject.transform.SetPositionAndRotation(position.position, position.rotation);
            }
        }

        protected override void OnStartServer()
        {
            foreach (var networkObject in networkObjects)
            {
                Spawn(Instantiate(networkObject));
            }
        }

        private Transform GetRandomPosition()
        {
            var count = positions.Length;
            if (count == 0)
            {
                return null;
            }
            
            var index = Random.Range(0, count);
            return positions[index];
        }
    }
}