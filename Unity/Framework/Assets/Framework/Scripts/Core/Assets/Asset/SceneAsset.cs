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

        protected AsyncOperation operation;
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

            if (operation == null)
            {
                operation = SceneManager.LoadSceneAsync(sceneName, mode);
            }

            if (operation == null)
            {
                OnAssetsLoaded();
                return false;
            }

            if (!operation.isDone)
            {
                progress = operation.progress;
                return true;
            }

            OnAssetsLoaded();
            return false;
        }

        public AsyncOperation Unload(bool release = true)
        {
            if (release)
            {
                Release();
            }

            AsyncOperation asyncOperation = null;
            if (mode == LoadSceneMode.Additive)
            {
                asyncOperation = SceneManager.UnloadSceneAsync(sceneName);
            }

            return asyncOperation;
        }

        protected override void OnAssetsLoaded(Object[] assets = null)
        {
            scene = SceneManager.GetSceneByName(sceneName);

            progress = 1;
            isDone = true;
            isError = operation == null || !operation.isDone || scene == null;
            if (isError)
            {
                Log.Error($"load scene asset failed: {name}");
            }
            
            InvokeComplete();
            operation = null;
        }

        public override void Dispose()
        {
            sceneName = "";
            scene = default;
            operation = null;
            mode = LoadSceneMode.Additive;
            base.Dispose();
        }
    }
}