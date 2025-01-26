using Framework.Serialization;

namespace Framework.Netcode
{
    public class CreateObjetMessage : INetworkMessage
    {
        internal NetworkObject.SceneObject sceneObject;
        
        public void Serialize(BufferWriter writer)
        {
            sceneObject.Serialize(writer);
        }

        public bool Deserialize(BufferReader reader, in NetworkMessageContext context)
        {
            sceneObject.Deserialize(reader);
            return true;
        }

        public void Handle(in NetworkMessageContext context)
        {
            var networkManager = context.networkManager;
            var networkObject = networkManager.spawnManager.CreateLocalNetworkObject(sceneObject);
            networkManager.spawnManager.SpawnNetworkObjectLocally(networkObject, sceneObject.networkObjectId, (NetworkObjectType)sceneObject.objectType, sceneObject.ownerClientId);
        }
        
        public void Dispose()
        {
            
        }
    }
}