using Framework.Serialization;

namespace Framework.Netcode
{
    internal struct TimeSyncMessage : INetworkMessage
    {
        public int tick;
        
        public void Serialize(BufferWriter writer)
        {
            writer.Write(tick);
        }

        public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            if (context.networkManager.isServer)
            {
                return false;
            }
            
            reader.Read(out tick);
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            var networkManager = context.networkManager;
            var time = new NetworkTime(networkManager.networkConfig.tickRate, tick);
            networkManager.timeSystem.SyncTime(time.time);
        }

        public void Dispose()
        {
            
        }
    }
}