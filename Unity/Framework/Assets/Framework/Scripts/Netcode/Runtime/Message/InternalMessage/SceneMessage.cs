using Framework.Serialization;

namespace Framework.Netcode
{
    internal struct SceneMessage : INetworkMessage
    {
        public string sceneName;
        public SceneOperation sceneOperation;

        public void Serialize(BufferWriter writer)
        {
            writer.Write(sceneName);
            writer.Write(sceneOperation);
        }

        public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out sceneName);
            reader.Read(out sceneOperation);
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            // if (context.networkManager.isServer)
            // {
            //     context.networkManager.networkClient.Ready();
            // }
            // else
            // {
            //     if (string.IsNullOrEmpty(sceneName))
            //     {
            //         context.networkManager.networkClient.Ready();
            //     }
            //     else
            //     {
            //         context.networkManager.ProcessScene(sceneName, sceneOperation);
            //     }
            // }
            
            if (string.IsNullOrEmpty(sceneName))
            {
                context.networkManager.networkClient.Ready();
            }
            else if (!context.networkManager.isServer)
            {
                context.networkManager.ProcessScene(sceneName, sceneOperation);
            }
        }

        public void Dispose()
        {
            
        }
    }
}