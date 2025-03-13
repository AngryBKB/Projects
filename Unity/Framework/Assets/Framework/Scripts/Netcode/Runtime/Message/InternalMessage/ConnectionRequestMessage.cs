using Framework.Serialization;

namespace Framework.Netcode
{
    internal struct ConnectionRequestMessage : INetworkMessage
    {
        public void Serialize(BufferWriter writer)
        {
            
        }

        public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            var networkManager = context.networkManager;
            
            var message = new ConnectionResponseMessage();
            message.tick = networkManager.tick;
                
            var sceneData = new SceneData(networkManager.sceneManager.networkSceneName, SceneOperation.Single);
            message.sceneData = sceneData;
                
            connection.Send(message);
        }
        
        public void Dispose()
        {
            
        }
    }
}