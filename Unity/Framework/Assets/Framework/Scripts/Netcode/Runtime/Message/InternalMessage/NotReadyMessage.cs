using Framework.Serialization;

namespace Framework.Netcode
{
    internal struct NotReadyMessage : INetworkMessage
    {
        public void Serialize(BufferWriter writer)
        {
            
        }

        public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            context.networkManager.networkClient.NotReady();
        }

        public void Dispose()
        {
            
        }
    }
}