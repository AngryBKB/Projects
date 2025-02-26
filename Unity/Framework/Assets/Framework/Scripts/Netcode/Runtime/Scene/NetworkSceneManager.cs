using UnityEngine;

namespace Framework.Netcode
{
    public class NetworkSceneManager
    {
        internal NetworkManager networkManager;
        private INetworkSceneLoadHandler loadHandler;
        private AsyncOperation asyncOperation;
        internal string networkSceneName = "";

        internal void Initialize(NetworkManager networkManager)
        {
            this.networkManager = networkManager;
            loadHandler = new DefaultNetworkSceneLoadHandler();
            loadHandler.Initialize();
            loadHandler.onHandleComplete += OnHandleComplete;
        }

        public void HandleScene(string sceneName, SceneOperation sceneOperation)
        {
            loadHandler.Handle(sceneName, sceneOperation);
            if (sceneOperation == SceneOperation.Single)
            {
                networkSceneName = sceneName;
            }
        }

        private void OnHandleComplete(string sceneName, SceneOperation sceneOperation)
        {
            networkManager.OnEndSceneProcess(sceneName, sceneOperation);
        }

        internal void Shutdown()
        {
            loadHandler.onHandleComplete -= OnHandleComplete;
            loadHandler.Shutdown();
            loadHandler = null;
            networkManager = null;
        }
    }

    public enum SceneOperation
    {
        Single,
        Additive,
        Unload,
    }
}