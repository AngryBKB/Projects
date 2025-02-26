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
            networkManager.tickSystem.onTick += OnTick;
        }
        
        public void MarkDirty(NetworkObject networkObject)
        {
            pendingNetworkObjects.Add(networkObject);
        }

        private void OnTick()
        {
            dirtyNetworkObjects.AddRange(pendingNetworkObjects);
            pendingNetworkObjects.Clear();

            foreach (var networkObject in dirtyNetworkObjects)
            {
                networkObject.PreUpdateNetworkVariableToObservers();
            }
            
            if (networkManager.isServer)
            {
                foreach (var networkObject in dirtyNetworkObjects)
                {
                    networkObject.UpdateNetworkVariableToObservers();
                }
            }
            else
            {
                foreach (var networkObject in dirtyNetworkObjects)
                {
                    networkObject.UpdateNetworkVariableToServer();
                }
            }
  
            foreach (var networkObject in dirtyNetworkObjects)
            {
                networkObject.PostUpdateNetworkVariableToObservers();
            }
            
            dirtyNetworkObjects.Clear();
        }

        internal void Shutdown()
        {
            networkManager.tickSystem.onTick -= OnTick;
            dirtyNetworkObjects.Clear();
            pendingNetworkObjects.Clear();
            networkManager = null;
        }
    }
}