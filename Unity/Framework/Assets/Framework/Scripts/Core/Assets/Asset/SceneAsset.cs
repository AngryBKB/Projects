using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Framework.Core
{
    public class SceneAsset : Asset
    {
        public Scene scene { get; private set; }

        protected virtual string scenePath
        {
            get
            {
                return name;
            }
        }

        protected AsyncOperation loadOperation;
        protected AsyncOperation unloadOperation;
        protected LoadSceneMode mode = LoadSceneMode.Additive;

        internal SceneAsset(string name) : base(name, typeof(Object))
        {
            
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
            AssetLoadCompleted();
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
                scene = default;
            }
            
            return unloadOperation;
        }

        protected override void OnAssetLoadCompleted()
        {
            if (loadOperation == null || !loadOperation.isDone)
            {
                isError = true;
            }
            else
            {
                scene = SceneManager.GetSceneByPath(scenePath);
                isError = !scene.IsValid();
            }
            
            loadOperation = null;
        }

        public override void Dispose()
        {
            scene = default;
            loadOperation = null;
            mode = LoadSceneMode.Additive;
            base.Dispose();
        }
    }
}