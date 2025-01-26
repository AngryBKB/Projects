using Framework.Serialization;

namespace Framework.Netcode
{
    public class DestroyObjectMessage : INetworkMessage
    {
        public uint networkObjectId;
        public bool destroyGameObject;
        
        public void Serialize(BufferWriter writer)
        {
            writer.Write(networkObjectId);
            writer.Write(destroyGameObject);
        }

        public bool Deserialize(BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out networkObjectId);
            reader.Read(out destroyGameObject);
            
            return true;
        }

        public void Handle(in NetworkMessageContext context)
        {
            var networkManager = context.networkManager;
            networkManager.spawnManager.DespawnNetworkObject(networkObjectId, destroyGameObject);
        }
        
        public void Dispose()
        {
            
        }
    }
}