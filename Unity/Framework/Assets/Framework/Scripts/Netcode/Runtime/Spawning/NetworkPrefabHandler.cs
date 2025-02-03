using System.Collections.Generic;
using UnityEngine;

namespace Framework.Netcode
{
    public class NetworkPrefabHandler
    {
        public readonly Dictionary<uint, INetworkPrefabInstanceHandler> handlers = new Dictionary<uint, INetworkPrefabInstanceHandler>();

        public bool RegisterHandler(NetworkObject networkObject, INetworkPrefabInstanceHandler handler)
        {
            var assetId = networkObject.assetId;
            return RegisterHandler(assetId, handler);
        }

        private bool RegisterHandler(uint assetId, INetworkPrefabInstanceHandler handler)
        {
            if (!handlers.ContainsKey(assetId))
            {
                handlers.Add(assetId, handler);
                return true;
            }

            return false;
        }

        public void UnregisterHandler(NetworkObject networkObject)
        {
            var assetId = networkObject.assetId;
            UnregisterHandler(assetId);
        }

        private void UnregisterHandler(uint assetId)
        {
            handlers.Remove(assetId);
        }

        internal bool HandleInstantiate(uint assetId, Vector3 position, Quaternion rotation, out NetworkObject networkObject)
        {
            if (handlers.TryGetValue(assetId, out var handler))
            {
                networkObject = handler.Instantiate(position, rotation);
                return true;
            }

            networkObject = null;
            return false;
        }
        
        internal bool HandleDestroy(NetworkObject networkObject)
        {
            if (handlers.TryGetValue(networkObject.assetId, out var handler))
            {
                handler.Destroy(networkObject);
                return true;
            }

            return false;
        }
        
        internal void Shutdown()
        {
            foreach (var handler in handlers.Values)
            {
                handler.Shutdown();
            }
            
            handlers.Clear();
        }
    }

    public interface INetworkPrefabInstanceHandler
    {
        NetworkObject Instantiate(Vector3 position, Quaternion rotation);
        void Destroy(NetworkObject networkObject);
        void Shutdown();
    }
}