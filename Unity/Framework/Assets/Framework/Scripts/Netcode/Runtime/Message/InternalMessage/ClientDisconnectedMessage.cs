namespace Framework.Netcode
{
    public class ClientDisconnectedMessage : INetworkMessage
    {
        public int clientId;
        
        public void Serialize(BufferWriter writer)
        {
            writer.Write(clientId);
        }

        public bool Deserialize(BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out clientId);
            return true;
        }

        public void Handle(in NetworkMessageContext context)
        {
            context.networkManager.connectionManager.HandleClientDisconnectedMessage(clientId);
        }

        public void Dispose()
        {
            
        }
    }
}