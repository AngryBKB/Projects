using System.Collections.Generic;

namespace Framework.Netcode
{
    internal class NetworkBehaviourUpdater
    {
        private NetworkManager networkManager;
        private readonly List<NetworkObject> dirtyNetworkObjects = new List<NetworkObject>();
        private readonly HashSet<NetworkObject> pendingNetworkObjects = new HashSet<NetworkObject>();

        public void Initialize(NetworkManager networkManager)
        {
            this.networkManager = networkManager;
        }
        
        public void MarkDirty(NetworkObject networkObject)
        {
            pendingNetworkObjects.Add(networkObject);
        }

        public void RemoveFromDirty(NetworkObject networkObject)
        {
            pendingNetworkObjects.Remove(networkObject);
        }

        internal void Update()
        {
            dirtyNetworkObjects.AddRange(pendingNetworkObjects);
            pendingNetworkObjects.Clear();

            foreach (var networkObject in dirtyNetworkObjects)
            {
                networkObject.PreUpdateNetworkVariablesToObservers();
            }
            
            if (networkManager.isServer)
            {
                foreach (var networkObject in dirtyNetworkObjects)
                {
                    networkObject.UpdateNetworkVariablesToObservers();
                }
            }
            else
            {
                foreach (var networkObject in dirtyNetworkObjects)
                {
                    networkObject.UpdateNetworkVariablesToServer();
                }
            }
  
            foreach (var networkObject in dirtyNetworkObjects)
            {
                networkObject.PostUpdateNetworkVariablesToObservers();
            }
            
            dirtyNetworkObjects.Clear();
        }

        internal void Shutdown()
        {
            dirtyNetworkObjects.Clear();
            pendingNetworkObjects.Clear();
            networkManager = null;
        }
    }
}