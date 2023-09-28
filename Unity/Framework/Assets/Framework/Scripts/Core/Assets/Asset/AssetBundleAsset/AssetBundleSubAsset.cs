using System;
using UnityEngine;

namespace Framework.Core
{
    public class AssetBundleSubAsset : Asset
    {
        private AssetBundleFile[] files;
        protected AssetBundleRequest assetRequest;

        private AssetBundle assetBundle
        {
            get { return files[0].assetBundle; }
        }

        internal AssetBundleSubAsset(string name, string key, Type type, AssetBundleFile[] files) : base(name, key, type)
        {
            this.files = files;
            foreach (var file in files)
            {
                file.Retain();
            }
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
                if (assetRequest == null)
                {
                    if (assetBundle != null)
                    {
                        allAssets = assetBundle.LoadAssetWithSubAssets(name, type);
                        if (allAssets.Length > 0)
                        {
                            asset = allAssets[0];
                        }
                    }
                }
                else
                {
                    asset = assetRequest.asset;
                    allAssets = assetRequest.allAssets;
                }

                AssetLoadCompleted();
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
                        AssetLoadCompleted();
                        return false;
                    }
                }

                progress = temp * 0.5f / files.Length;
                
                if (!done)
                {
                    return true;
                }

                assetRequest = assetBundle.LoadAssetWithSubAssetsAsync(name, type);
            }

            if (!assetRequest.isDone)
            {
                progress = assetRequest.progress * 0.5f + 0.5f;
                return true;
            }

            asset = assetRequest.asset;
            allAssets = assetRequest.allAssets;
            AssetLoadCompleted();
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