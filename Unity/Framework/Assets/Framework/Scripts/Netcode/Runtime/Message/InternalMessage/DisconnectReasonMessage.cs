using Framework.Serialization;

namespace Framework.Netcode
{
    public class DisconnectReasonMessage : INetworkMessage
    {
        public string reason;
        
        public void Serialize(BufferWriter writer)
        {
            writer.Write(reason);
        }

        public bool Deserialize(BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out reader);
            return true;
        }

        public void Handle(in NetworkMessageContext context)
        {
            context.networkManager.connectionManager.disconnectReason = reason;
        }

        public void Dispose()
        {
            
        }
    }
}