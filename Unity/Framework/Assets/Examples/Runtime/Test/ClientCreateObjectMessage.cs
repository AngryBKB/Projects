using Framework.Netcode;
using Framework.Serialization;

namespace Examples
{
    public struct ClientCreateObjectMessage : INetworkMessage
    {
        public uint assetId;
        
        public void Serialize(BufferWriter writer)
        {
            writer.Write(assetId);
        }

        public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out assetId);
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            var networkObject = context.networkManager.spawnManager.CreateNetworkObject(assetId);
            var networkManager = context.networkManager;
            networkManager.Spawn(networkObject, (NetworkConnectionToClient)connection);

            var networkManagerTest = (NetworkManagerTest)networkManager;
            networkManagerTest.networkObjects.Add(networkObject);
        }

        public void Dispose()
        {
            
        }
    }
}