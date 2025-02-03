using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Framework.Netcode
{
    public class DefaultNetworkSceneLoadHandler : INetworkSceneLoadHandler
    {
        public event Action<string, SceneOperation> onHandleComplete;
        
        public void Initialize()
        {
            
        }

        public void Handle(string sceneName, SceneOperation sceneOperation)
        {
            AsyncOperation asyncOperation;
            switch (sceneOperation)
            {
                case SceneOperation.Single:
                    asyncOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
                    break;
                case SceneOperation.Additive:
                    asyncOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
                    break;
                case SceneOperation.Unload:
                    asyncOperation = SceneManager.UnloadSceneAsync(sceneName, UnloadSceneOptions.UnloadAllEmbeddedSceneObjects);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(sceneOperation), sceneOperation, null);
            }
            
            if (asyncOperation != null)
            {
                asyncOperation.completed += _ =>
                {
                    InvokeComplete(sceneName, sceneOperation);
                };
            }
        }

        private void InvokeComplete(string sceneName, SceneOperation sceneOperation)
        {
            if (onHandleComplete != null)
            {
                onHandleComplete.Invoke(sceneName, sceneOperation);
            }
        }
        
        public void Shutdown()
        {
            
        }
    }
}