using Framework.Serialization;

namespace Framework.Netcode
{
    public class ConnectionRequestMessage : INetworkMessage
    {
        public byte[] connectionData;

        public void Serialize(BufferWriter writer)
        {
            writer.Write(connectionData);
        }

        public bool Deserialize(BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out connectionData);
            return true;
        }

        public void Handle(in NetworkMessageContext context)
        {
            context.networkManager.connectionManager.HandleConnectionRequest(context.senderId);
        }

        public void Dispose()
        {
            
        }
    }
}