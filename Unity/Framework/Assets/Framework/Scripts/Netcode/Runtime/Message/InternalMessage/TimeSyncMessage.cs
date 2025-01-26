using Framework.Serialization;

namespace Framework.Netcode
{
    public class TimeSyncMessage : INetworkMessage
    {
        public int tick;
        
        public void Serialize(BufferWriter writer)
        {
            writer.Write(tick);
        }

        public bool Deserialize(BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out tick);
            return true;
        }

        public void Handle(in NetworkMessageContext context)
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