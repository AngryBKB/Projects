using Framework.Logger;
using Framework.Serialization;

namespace Framework.Netcode
{
    internal struct ConnectionResponseMessage : INetworkMessage
    {
        public int tick;
        
        public void Serialize(BufferWriter writer)
        {
            writer.Write(tick);
        }

        public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out tick);
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            var networkManager = context.networkManager;
            var networkTime = new NetworkTime(networkManager.networkConfig.tickRate, tick);
            networkManager.timeSystem.SyncTime(networkTime.time);
            Log.Error(nameof(ConnectionResponseMessage));
        }

        public void Dispose()
        {
            
        }
    }
}