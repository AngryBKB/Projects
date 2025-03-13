using Framework.Serialization;

namespace Framework.Netcode
{
    internal struct ConnectionResponseMessage : INetworkMessage
    {
        public int tick;
        public SceneData sceneData;
        
        public void Serialize(BufferWriter writer)
        {
            writer.Write(tick);
            sceneData.Serialize(writer);
        }

        public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out tick);
            sceneData.Deserialize(reader);
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            var networkManager = context.networkManager;
            var networkTime = new NetworkTime(networkManager.networkConfig.tickRate, tick);
            networkManager.timeSystem.SyncTime(networkTime.time);
            
            SceneMessage.Handle(context, sceneData);
        }

        public void Dispose()
        {
            
        }
    }
}