using Framework.Serialization;

namespace Framework.Netcode
{
    internal struct PingMessage : INetworkMessage
    {
        public float localTime;

        public void Serialize(BufferWriter writer)
        {
            writer.Write(localTime);
        }

        public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out localTime);
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            var message = new PongMessage();
            message.localTime = localTime;
            connection.Send(message);
        }
        
        public void Dispose()
        {
            
        }
    }
}