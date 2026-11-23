using System;
using Framework.Logger;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Framework.Core
{
    public abstract class SceneAsset : Asset
    {
        public Scene scene { get; protected set; }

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
                Log.ErrorFormat("Cannot unload main scene. Use {0} method to change the main scene!", nameof(Assets.LoadScene));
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

        public override void Dispose()
        {
            if (scene.IsValid())
            {
                SceneManager.UnloadSceneAsync(scene);
                scene = default;
            }
            
            loadOperation = null;
            mode = LoadSceneMode.Additive;
            base.Dispose();
        }
    }
}