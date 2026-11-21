using System;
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

        internal AssetBundleAsset(string name, string key, Type type, AssetBundleFile[] files) : base(name, key, type)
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
                        asset = assetBundle.LoadAsset(name, type);
                    }
                }
                else
                {
                    // 异步加载未完成时访问会阻塞（stall）直到加载完成才返回，见 Unity 文档 AssetBundleRequest.asset
                    asset = assetRequest.asset;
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

                assetRequest = assetBundle.LoadAssetAsync(name, type);
            }

            if (!assetRequest.isDone)
            {
                progress = assetRequest.progress * 0.5f + 0.5f;
                return true;
            }

            asset = assetRequest.asset;
            AssetLoadCompleted();
            
            assetRequest = null;
            return false;
        }

        protected override void OnAssetLoadCompleted()
        {
            if (asset == null)
            {
                isError = true;
            }
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        internal override AssetsDebuggerAssetData CreateAssetsDebuggerAssetData()
        {
            var assetData = base.CreateAssetsDebuggerAssetData();
            assetData.fileDatas = new System.Collections.Generic.List<AssetsDebuggerFileData>(files.Length);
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
            assetRequest = null;
            base.Dispose();
        }
    }
}