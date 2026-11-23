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

        public bool CheckCanUnload()
        {
            if (!isDone)
            {
                Log.Error("Cannot unload scene while scene is not load complete!");
                return false;
            }
            
            if (loadOperation != null)
            {
                Log.Error("Cannot unload scene while scene is loading!");
                return false;
            }

            if (unloadOperation != null)
            {
                Log.Error("Cannot unload scene while scene is unloading!");
                return false;
            }
            
            if (mode == LoadSceneMode.Single)
            {
                Log.ErrorFormat("Cannot unload the main scene. Release the asset manually and use the {0} method to change the main scene!", nameof(Assets.LoadScene));
                return false;
            }

            if (!scene.IsValid())
            {
                Log.Error("Cannot unload scene while scene is not loaded!");
                return false;
            }

            return true;
        }
        
        internal AsyncOperation UnloadAsync()
        {
            // if (!CheckCanUnload())
            // {
            //     return null;
            // }

            isDone = false;
            isError = false;
            progress = 0;
            unloadOperation = SceneManager.UnloadSceneAsync(scene);
            scene = default;
            
            return unloadOperation;
        }

        public override void Dispose()
        {
            if (scene.IsValid())
            {
                if (mode == LoadSceneMode.Additive)
                {
                    SceneManager.UnloadSceneAsync(scene);
                }
                
                scene = default;
            }
            
            loadOperation = null;
            mode = LoadSceneMode.Additive;
            base.Dispose();
        }
    }
}