using Framework.Serialization;

namespace Framework.Netcode
{
    internal struct ReadyMessage : INetworkMessage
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
            var client = (NetworkConnectionToClient) connection;
            context.networkManager.ServerSetConnectionReady(client);
        }

        public void Dispose()
        {
            
        }
    }
}