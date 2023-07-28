using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Framework.Core
{
    public class SceneAsset : Asset
    {
        public Scene scene { get; private set; }

        protected string sceneName;

        protected AsyncOperation loadOperation;
        protected AsyncOperation unloadOperation;
        protected LoadSceneMode mode = LoadSceneMode.Additive;

        internal SceneAsset(string name) : base(name)
        {
            sceneName = Path.GetFileNameWithoutExtension(name);
        }

        internal override void Load(bool async)
        {
            if (!async)
            {
                throw new Exception("scene asset must be loaded asynchronously");
            }
        }

        internal override bool Update()
        {
            if (isDone)
            {
                return false;
            }

            if (unloadOperation != null)
            {
                if (!unloadOperation.isDone)
                {
                    return true;
                }

                unloadOperation = null;
            }

            if (loadOperation == null)
            {
                loadOperation = SceneManager.LoadSceneAsync(sceneName, mode);
                if (loadOperation == null)
                {
                    OnAssetsLoaded();
                    return false;
                }
            }

            if (!loadOperation.isDone)
            {
                progress = loadOperation.progress;
                return true;
            }

            OnAssetsLoaded();
            return false;
        }

        public AsyncOperation UnloadAsync()
        {
            if (!isDone)
            {
                Log.Error("Cannot unload scene while scene is not load complete!");
                return null;
            }
            
            if (mode == LoadSceneMode.Single)
            {
                Log.Error($"Cannot unload main scene. Use {nameof(Assets.LoadScene)} method to change the main scene!");
                return null;
            }
            
            Release();
            isDone = false;
            isError = false;
            progress = 0;

            if (scene.IsValid())
            {
                unloadOperation = SceneManager.UnloadSceneAsync(scene);
            }
            
            return unloadOperation;
        }

        protected override void OnAssetsLoaded(Object[] assets = null)
        {
            scene = SceneManager.GetSceneByName(sceneName);

            progress = 1;
            isDone = true;
            isError = loadOperation == null || !loadOperation.isDone || scene == null;
            if (isError)
            {
                Log.Error($"load scene asset failed: {name}");
            }
            
            InvokeComplete();
            loadOperation = null;
        }

        public override void Dispose()
        {
            sceneName = "";
            scene = default;
            loadOperation = null;
            mode = LoadSceneMode.Additive;
            base.Dispose();
        }
    }
}