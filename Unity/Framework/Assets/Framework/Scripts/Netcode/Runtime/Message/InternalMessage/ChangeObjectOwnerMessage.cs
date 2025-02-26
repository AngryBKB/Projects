using Framework.Logger;
using Framework.Serialization;

namespace Framework.Netcode
{
    internal struct ChangeObjectOwnerMessage : INetworkMessage
    {
        public uint networkObjectId;
        public bool isOwned;
        
        public void Serialize(BufferWriter writer)
        {
            writer.Write(networkObjectId);
            writer.Write(isOwned);
        }

        public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out networkObjectId);
            reader.Read(out isOwned);
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            var networkManager = context.networkManager;
            if (networkManager.spawnManager.FindSpawnedNetworkObject(networkObjectId, out var networkObject))
            {
                networkObject.isOwned = isOwned;
                networkObject.NotifyAuthority();
            }
            else
            {
                Log.ErrorFormat("NetworkObject {0} not found", networkObjectId);
            }
        }
        
        public void Dispose()
        {
            
        }
    }
}