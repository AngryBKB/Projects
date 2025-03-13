using Framework.Serialization;

namespace Framework.Netcode
{
    internal struct NamedMessage : INetworkMessage
    {
        private uint hash;
        private BufferReader bufferReader;

        private BufferWriter bufferWriter;

        public NamedMessage(uint hash, BufferWriter bufferWriter)
        {
            this.hash = hash;
            this.bufferWriter = bufferWriter;
            bufferReader = default;
        }
        
        public unsafe void Serialize(BufferWriter writer)
        {
            writer.Write(hash);
            writer.WriteBytes(bufferWriter.GetUnsafePtr(), bufferWriter.length);
        }

        public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out hash);
            bufferReader = reader;
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            var networkManager = connection.networkManager;
            networkManager.customMessageManager.HandleNamedMessage(connection, hash, bufferReader);
        }
        
        public void Dispose()
        {
            
        }
    }
}