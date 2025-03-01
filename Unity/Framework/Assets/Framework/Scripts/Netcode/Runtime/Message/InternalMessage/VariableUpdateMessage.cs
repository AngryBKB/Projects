using System;
using Framework.Logger;
using Framework.Serialization;

namespace Framework.Netcode
{
    internal struct VariableUpdateMessage : INetworkMessage
    {
        public uint networkObjectId;
        public ArraySegment<byte> payload;
        
        public void Serialize(BufferWriter writer)
        {
            writer.Write(networkObjectId);
            writer.Write(payload);
        }

        public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out networkObjectId);
            reader.Read(out payload);
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            var networkManager = context.networkManager;
            if (networkManager.spawnManager.FindSpawnedNetworkObject(networkObjectId, out var networkObject))
            {
                using var reader = new BufferReader(payload.Array);
                networkObject.UpdateNetworkVariables(reader, networkManager.isServer);
            }
            else
            {
                Log.ErrorFormat("can't find NetworkObject:{0}", networkObjectId);
            }
        }

        public void Dispose()
        {
            
        }
    }
}