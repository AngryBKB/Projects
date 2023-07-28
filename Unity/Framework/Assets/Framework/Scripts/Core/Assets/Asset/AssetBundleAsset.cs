using UnityEngine;

namespace Framework.Core
{
    public class AssetBundleAsset : Asset
    {
        private AssetBundleFile[] files;
        protected AssetBundleRequest assetRequest;

        private AssetBundle assetBundle
        {
            get { return files[0].assetBundle; }
        }

        internal AssetBundleAsset(string name, AssetBundleFile[] files) : base(name)
        {
            this.files = files;
        }

        internal override void Load(bool async)
        {
            if (isDone)
            {
                return;
            }

            foreach (var file in files)
            {
                file.Load(async);
            }

            if (!async)
            {
                Object[] assets = null;
                if (assetRequest == null)
                {
                    if (assetBundle != null)
                    {
                        assets = assetBundle.LoadAssetWithSubAssets(name);
                    }
                }
                else
                {
                    assets = assetRequest.allAssets;
                }

                OnAssetsLoaded(assets);
            }
        }

        internal override bool Update()
        {
            if (isDone)
            {
                return false;
            }

            if (assetRequest == null)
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
                        OnAssetsLoaded();
                        return false;
                    }
                }

                progress = temp * 0.5f / files.Length;
                
                if (!done)
                {
                    return true;
                }

                assetRequest = assetBundle.LoadAssetWithSubAssetsAsync(name);
            }

            if (!assetRequest.isDone)
            {
                progress = assetRequest.progress * 0.5f + 0.5f;
                return true;
            }

            OnAssetsLoaded(assetRequest.allAssets);
            assetRequest = null;
            return false;
        }

        public override void Dispose()
        {
            foreach (var file in files)
            {
                file.Release();
            }

            files = null;
            assetRequest = null;
            base.Dispose();
        }
    }
}