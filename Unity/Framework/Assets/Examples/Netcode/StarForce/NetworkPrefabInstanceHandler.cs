using System.Collections.Generic;
using Framework.Netcode;
using UnityEngine;

namespace Examples.Netcode.StarForce
{
    public class NetworkPrefabInstanceHandler : INetworkPrefabInstanceHandler
    {
        private readonly NetworkObject prefab;
        private readonly List<NetworkObject> networkObjects = new List<NetworkObject>();

        public NetworkPrefabInstanceHandler(NetworkObject prefab)
        {
            this.prefab = prefab;
        }

        public NetworkObject Instantiate(Vector3 position, Quaternion rotation)
        {
            NetworkObject networkObject;

            var count = networkObjects.Count;
            if (count > 0)
            {
                var last = count - 1;
                networkObject = networkObjects[last];
                networkObjects.RemoveAt(last);

                networkObject.transform.SetPositionAndRotation(position, rotation);
            }
            else
            {
                networkObject = Object.Instantiate(prefab, position, rotation);
            }

            networkObject.gameObject.SetActive(true);
            return networkObject;
        }

        public void Destroy(NetworkObject networkObject)
        {
            networkObjects.Add(networkObject);
            networkObject.gameObject.SetActive(false);
        }

        public void Shutdown()
        {
            foreach (var networkObject in networkObjects)
            {
                if (networkObject != null)
                {
                    Object.Destroy(networkObject.gameObject);
                }
            }

            networkObjects.Clear();
        }
    }
}