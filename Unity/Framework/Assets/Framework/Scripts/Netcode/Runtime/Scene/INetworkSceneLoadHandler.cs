using System;

namespace Framework.Netcode
{
    public interface INetworkSceneLoadHandler
    {
        event Action<string, SceneOperation> onHandleComplete;
        void Initialize();
        void Handle(string sceneName, SceneOperation sceneOperation);
        void Shutdown();
    }
}