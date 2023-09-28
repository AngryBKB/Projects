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

                loadOperation = SceneManager.LoadSceneAsync(sceneName, mode);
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