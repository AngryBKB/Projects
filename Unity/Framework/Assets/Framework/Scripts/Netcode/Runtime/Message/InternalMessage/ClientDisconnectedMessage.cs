using Framework.Serialization;

namespace Framework.Netcode
{
    public struct ClientDisconnectedMessage : INetworkMessage
    {
        public uint clientId;
        
        public void Serialize(BufferWriter writer)
        {
            writer.Write(clientId);
        }

        public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out clientId);
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            
        }

        public void Dispose()
        {
            
        }
    }
}