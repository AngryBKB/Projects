using Framework.Logger;
using Framework.Serialization;

namespace Framework.Netcode
{
    internal struct ChangeObjectPlayerMessage : INetworkMessage
    {
        public uint networkObjectId;
        public bool isOwned;
        public bool isPlayerObject;
        public bool isLocalPlayer;
        
        public void Serialize(BufferWriter writer)
        {
            writer.Write(networkObjectId);
            writer.Write(isOwned);
            writer.Write(isPlayerObject);
            writer.Write(isLocalPlayer);
        }

        public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out networkObjectId);
            reader.Read(out isOwned);
            reader.Read(out isPlayerObject);
            reader.Read(out isLocalPlayer);
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            var networkManager = context.networkManager;
            if (networkManager.spawnManager.FindSpawnedNetworkObject(networkObjectId, out var networkObject))
            {
                networkObject.isPlayerObject = isPlayerObject;
                networkObject.isOwned = isOwned;
                networkObject.NotifyAuthority();
                
                var previousIsLocalPlayer = networkObject.isLocalPlayer;
                if (previousIsLocalPlayer != isLocalPlayer)
                {
                    var networkClient = networkManager.networkClient;
                    networkObject.isLocalPlayer = isLocalPlayer;
                    if (previousIsLocalPlayer)
                    {
                        networkObject.OnStopLocalPlayer();
                        networkClient.playerObject = null;
                    }
                
                    if (isLocalPlayer)
                    {
                        networkClient.playerObject = networkObject;
                        networkObject.OnStartLocalPlayer();
                    }
                }
            }
            else if (!connection.isLocalConnection)
            {
                Log.ErrorFormat("NetworkObject {0} not found", networkObjectId);
            }
        }
        
        public void Dispose()
        {
            
        }
    }
}