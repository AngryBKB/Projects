using Framework.Serialization;

namespace Framework.Netcode
{
    internal struct DestroyObjectMessage : INetworkMessage
    {
        public uint networkObjectId;
        
        public void Serialize(BufferWriter writer)
        {
            writer.Write(networkObjectId);
        }

        public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out networkObjectId);
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            var networkClient = context.networkManager.networkClient;
            if (connection.isLocalConnection)
            {
                var playerObject = networkClient.playerObject;
                if (playerObject != null && playerObject.networkObjectId == networkObjectId)
                {
                    networkClient.playerObject = null;
                }
            }
            else
            {
                networkClient.DespawnNetworkObject(networkObjectId);
            }
        }
        
        public void Dispose()
        {
            
        }
    }
}