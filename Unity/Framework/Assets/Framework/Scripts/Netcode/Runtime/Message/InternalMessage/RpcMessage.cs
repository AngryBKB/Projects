using Framework.Serialization;

namespace Framework.Netcode
{
    internal struct RpcMessage : INetworkMessage
    {
        public RpcMetadata metadata;

        public BufferWriter bufferWriter;
        public BufferReader bufferReader;

        public RpcMessage(in RpcMetadata metadata, in BufferWriter writer)
        {
            this.metadata = metadata;
            bufferWriter = writer;
            bufferReader = default;
        }
        
        public unsafe void Serialize(BufferWriter writer)
        {
            writer.Write(metadata);
            writer.WriteBytes(bufferWriter.GetUnsafePtr(), bufferWriter.length);
        }

        public unsafe bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out metadata);

            var size = reader.length - reader.position;
            bufferReader = BufferPool.GetReaderInternal(size);
            bufferReader.CopyFrom(reader.GetUnsafePtrAtCurrentPosition(), size, size, 0);
            
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            RpcMessageHelpers.HandleRpc(context.networkManager, connection, metadata, bufferReader);
        }
        
        public void Dispose()
        {
            BufferPool.Release(bufferReader);
        }
    }
    
    public readonly struct RpcMetadata
    {
        public readonly uint networkObjectId;
        public readonly byte networkBehaviourId;
        public readonly uint methodId;

        public RpcMetadata(uint networkObjectId, byte networkBehaviourId, uint methodId)
        {
            this.networkObjectId = networkObjectId;
            this.networkBehaviourId = networkBehaviourId;
            this.methodId = methodId;
        }
    }
}