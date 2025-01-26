using Framework.Serialization;

namespace Framework.Netcode
{
    public class ClientConnectedMessage : INetworkMessage
    {
        public uint clientId;
        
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
            context.networkManager.connectionManager.HandleClientConnectedMessage(clientId);
        }

        public void Dispose()
        {
            
        }
    }
}