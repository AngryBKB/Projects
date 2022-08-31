using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Framework.Core
{
    public class SceneAsset : Asset
    {
        public UnityEngine.SceneManagement.Scene scene { get; private set; }

        private string sceneName;
        private AssetBundleFile[] files;
        private AsyncOperation operation;
        private LoadSceneMode mode = LoadSceneMode.Additive;

        internal SceneAsset(string name, AssetBundleFile[] files) : base(name)
        {
            this.files = files;
            sceneName = Path.GetFileNameWithoutExtension(name);
        }

#if UNITY_EDITOR
        internal SceneAsset(string name) : base(name)
        {
            sceneName = Path.GetFileNameWithoutExtension(name);
        }
#endif

        internal override void Load(bool async)
        {
            if (!async)
            {
                throw new Exception("scene asset must be loaded asynchronously");
            }

            if (isDone || operation != null)
            {
                return;
            }

            if (files != null)
            {
                foreach (var file in files)
                {
                    file.Load(true);
                }   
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
                if (files != null)
                {
                    var temp = 0f;
                    foreach (var file in files)
                    {
                        temp += file.progress;
                        if (file.Update())
                        {
                            progress = temp * 0.5f;
                            return true;
                        }

                        if (file.isError)
                        {
                            OnAssetsLoaded();
                            return false;
                        }
                    }
                }

                operation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName, mode);
            }

            if (operation == null)
            {
                OnAssetsLoaded();
                return false;
            }

            if (!operation.isDone)
            {
                progress = (operation.progress + 1f) * 0.5f;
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
                asyncOperation = UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(sceneName);
            }

            return asyncOperation;
        }

        protected override void OnAssetsLoaded(Object[] assets = null)
        {
            scene = UnityEngine.SceneManagement.SceneManager.GetSceneByName(sceneName);

            progress = 1;
            isDone = true;
            isError = operation == null || !operation.isDone;
            if (isError)
            {
                Log.Error($"load asset failed: {name}");
            }
            
            InvokeComplete();
            operation = null;
        }

        public override void Dispose()
        {
            if (files != null)
            {
                foreach (var file in files)
                {
                    file.Release();
                }
                
                files = null;
            }
            
            sceneName = "";
            scene = default;
            operation = null;
            mode = LoadSceneMode.Additive;
            base.Dispose();
        }
    }
}