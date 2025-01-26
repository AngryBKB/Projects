using Framework.Serialization;
using Unity.Collections;

namespace Framework.Netcode
{
    public class ConnectionResponseMessage : INetworkMessage
    {
        public uint clientId;
        public int tick;
        public NativeArray<uint> connectedClientIds;
        
        public void Serialize(BufferWriter writer)
        {
            writer.Write(clientId);
            writer.Write(tick);
            writer.Write(connectedClientIds);
        }

        public bool Deserialize(BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out clientId);
            reader.Read(out tick);
            reader.Read(out connectedClientIds, Allocator.TempJob);
            return true;
        }

        public void Handle(in NetworkMessageContext context)
        {
            context.networkManager.connectionManager.HandleConnectionResponse(this);
        }

        public void Dispose()
        {
            connectedClientIds.Dispose();
        }
    }
}