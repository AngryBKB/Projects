using Framework.Serialization;

namespace Framework.Netcode
{
    internal struct SceneMessage : INetworkMessage
    {
        public SceneData sceneData;

        public void Serialize(BufferWriter writer)
        {
            sceneData.Serialize(writer);
        }

        public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            sceneData.Deserialize(reader);
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            Handle(context, sceneData);
        }

        public static void Handle(in NetworkMessageContext context, SceneData sceneData)
        {
            if (string.IsNullOrEmpty(sceneData.sceneName))
            {
                context.networkManager.networkClient.Ready();
            }
            else if (!context.networkManager.isServer)
            {
                context.networkManager.ProcessScene(sceneData.sceneName, sceneData.sceneOperation);
            }
        }

        public void Dispose()
        {
            
        }
    }

    public struct SceneData
    {
        public string sceneName;
        public SceneOperation sceneOperation;

        public SceneData(string sceneName, SceneOperation sceneOperation)
        {
            this.sceneName = sceneName;
            this.sceneOperation = sceneOperation;
        }

        public void Serialize(BufferWriter writer)
        {
            writer.Write(sceneName);
            writer.Write(sceneOperation);
        }

        public void Deserialize(BufferReader reader)
        {
            reader.Read(out sceneName);
            reader.Read(out sceneOperation);
        }
    }
}