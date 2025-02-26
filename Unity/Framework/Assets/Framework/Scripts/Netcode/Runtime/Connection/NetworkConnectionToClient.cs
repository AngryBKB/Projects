using System.Collections.Generic;

namespace Framework.Netcode
{
    public class NetworkConnectionToClient : NetworkConnection
    {
        protected NetworkServer networkServer;
        public bool isReady { get; internal set; }
        internal readonly HashSet<NetworkObject> ownedNetworkObjects = new HashSet<NetworkObject>();
        internal readonly HashSet<NetworkObject> observingNetworkObjects = new HashSet<NetworkObject>();

        internal NetworkConnectionToClient(NetworkManager networkManager, int channelId) : base(networkManager, channelId)
        {
            networkServer = networkManager.networkServer;
        }

        internal void AddOwnedNetworkObject(NetworkObject obj)
        {
            ownedNetworkObjects.Add(obj);
        }

        internal void RemoveOwnedNetworkObject(NetworkObject obj)
        {
            ownedNetworkObjects.Remove(obj);
        }

        internal void DestroyOwnedObjects()
        {
            var networkObjects = new HashSet<NetworkObject>(ownedNetworkObjects);

            if (playerObject != null)
            {
                networkServer.RemovePlayerForConnection(this);
            }
            
            foreach (var networkObject in networkObjects)
            {
                if (networkObject != null)
                {
                    networkServer.DespawnNetworkObject(networkObject);
                }
            }
            
            ownedNetworkObjects.Clear();
        }

        internal void AddToObserving(NetworkObject obj)
        {
            observingNetworkObjects.Add(obj);
            networkServer.ShowNetworkObjectForConnection(obj, this);
        }

        internal void RemoveFromObserving(NetworkObject obj, bool sendMessage = true)
        {
            observingNetworkObjects.Remove(obj);
            if (sendMessage)
            {
                networkServer.HideNetworkObjectForConnection(obj, this);
            }
        }

        internal void ClearObserving()
        {
            var networkObjects = new HashSet<NetworkObject>(observingNetworkObjects);
            foreach (var networkObject in networkObjects)
            {
                if (networkObject != null)
                {
                    networkObject.RemoveObserver(this);
                }
            }
            
            observingNetworkObjects.Clear();
        }

        public void DestroyNetworkObjects()
        {
            DestroyOwnedObjects();
            ClearObserving();
        }
        
        public override void Disconnect()
        {
            isReady = false;
            base.Disconnect();
        }

        public override void Cleanup()
        {
            isReady = false;
            ownedNetworkObjects.Clear();
            observingNetworkObjects.Clear();
            base.Cleanup();
        }
    }
}