using UnityEngine.SceneManagement;

namespace Framework.Core
{
    public class AssetBundleSceneAsset : SceneAsset
    {
        private AssetBundleFile[] files;

        internal AssetBundleSceneAsset(string name, AssetBundleFile[] files) : base(name)
        {
            this.files = files;
            foreach (var file in files)
            {
                file.Retain();
            }

#if UNITY_EDITOR
            files[0].isScene = true;
#endif
        }
        
        internal override void Load(bool async)
        {
            base.Load(async);

            if (isDone || loadOperation != null)
            {
                return;
            }

            foreach (var file in files)
            {
                file.Load(true);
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
                var temp = 0f;
                var done = true;
                foreach (var file in files)
                {
                    temp += file.progress;
                    if (file.Update())
                    {
                        done = false;
                    }

                    if (file.isError)
                    {
                        AssetLoadCompleted();
                        return false;
                    }
                }

                progress = temp * 0.5f / files.Length;
                
                if (!done)
                {
                    return true;
                }

                loadOperation = SceneManager.LoadSceneAsync(name, mode);
                if (loadOperation == null)
                {
                    AssetLoadCompleted();
                    return false;
                }
            }

            if (!loadOperation.isDone)
            {
                progress = loadOperation.progress * 0.5f + 0.5f;
                return true;
            }

            AssetLoadCompleted();
            return false;
        }
        
        protected override void OnAssetLoadCompleted()
        {
            if (loadOperation == null || !loadOperation.isDone)
            {
                isError = true;
            }
            else
            {
                scene = SceneManager.GetSceneByPath(name);
                isError = !scene.IsValid();
            }

            loadOperation = null;

#if UNITY_EDITOR
            if (!isError)
            {
                var gameObjects = scene.GetRootGameObjects();
                foreach (var go in gameObjects)
                {
                    var renderers = go.GetComponentsInChildren<UnityEngine.Renderer>();
                    foreach (var renderer in renderers)
                    {
                        var materials = renderer.materials;
                        if (materials != null)
                        {
                            foreach (var mat in materials)
                            {
                                var shader = mat.shader;
                                if (shader != null)
                                {
                                    mat.shader = UnityEngine.Shader.Find(shader.name);
                                }
                            }
                        }
                    }
                }
            }
#endif
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        internal override AssetsDebuggerAssetData CreateAssetsDebuggerAssetData()
        {
            var assetData = base.CreateAssetsDebuggerAssetData();
            foreach (var file in files)
            {
                var fileData = file.CreateAssetsDebuggerFileData();
                assetData.fileDatas.Add(fileData);
            }

            return assetData;
        }
#endif
        
        public override void Dispose()
        {
            foreach (var file in files)
            {
                file.Release();
            }

            files = null;
            base.Dispose();
        }
    }
}