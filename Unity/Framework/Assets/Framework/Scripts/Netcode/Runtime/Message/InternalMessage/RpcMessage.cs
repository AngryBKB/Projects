using Framework.Serialization;

namespace Framework.Netcode
{
    public enum RpcType
    {
        Server,
        Client,
    }
    
    public struct ClientRpcMessage : INetworkMessage
    {
        public RpcMetadata metadata;

        public BufferWriter bufferWriter;
        public BufferReader bufferReader;
        
        public unsafe void Serialize(BufferWriter writer)
        {
            writer.Write(metadata);
            writer.WriteBytes(bufferWriter.GetUnsafePtr(), bufferWriter.length);
        }

        public unsafe bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out metadata);
            bufferReader = new BufferReader(reader.GetUnsafePtrAtCurrentPosition(), reader.length - reader.position);
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            RpcMessageHelpers.HandleRpc(context.networkManager, connection, metadata.networkObjectId, metadata.networkBehaviourId, metadata.methodId, bufferReader, RpcType.Client);
        }
        
        public void Dispose()
        {
            bufferReader.Dispose();
        }
    }
    
    public struct ServerRpcMessage : INetworkMessage
    {
        public RpcMetadata metadata;

        public BufferWriter bufferWriter;
        public BufferReader bufferReader;
        
        public unsafe void Serialize(BufferWriter writer)
        {
            writer.Write(metadata);
            writer.WriteBytes(bufferWriter.GetUnsafePtr(), bufferWriter.length);
        }

        public unsafe bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out metadata);
            bufferReader = new BufferReader(reader.GetUnsafePtrAtCurrentPosition(), reader.length - reader.position);
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            RpcMessageHelpers.HandleRpc(context.networkManager, connection, metadata.networkObjectId, metadata.networkBehaviourId, metadata.methodId, bufferReader, RpcType.Server);
        }
        
        public void Dispose()
        {
            bufferReader.Dispose();
        }
    }

    public struct RpcMetadata
    {
        public uint networkObjectId;
        public byte networkBehaviourId;
        public uint methodId;
    }
}