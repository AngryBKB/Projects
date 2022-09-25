using UnityEngine.SceneManagement;

namespace Framework.Core
{
    public class AssetBundleSceneAsset : SceneAsset
    {
        private AssetBundleFile[] files;
        internal AssetBundleSceneAsset(string name, AssetBundleFile[] files) : base(name)
        {
            this.files = files;
        }
        
        internal override void Load(bool async)
        {
            base.Load(async);

            if (isDone || operation != null)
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

            if (operation == null)
            {
                var temp = 0f;
                foreach (var file in files)
                {
                    temp += file.progress;
                    if (file.Update())
                    {
                        progress = temp / files.Length * 0.5f;
                        return true;
                    }

                    if (file.isError)
                    {
                        OnAssetsLoaded();
                        return false;
                    }
                }

                operation = SceneManager.LoadSceneAsync(sceneName, mode);
            }

            if (operation == null)
            {
                OnAssetsLoaded();
                return false;
            }

            if (!operation.isDone)
            {
                progress = 0.5f + operation.progress / 2;
                return true;
            }

            OnAssetsLoaded();
            return false;
        }
        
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