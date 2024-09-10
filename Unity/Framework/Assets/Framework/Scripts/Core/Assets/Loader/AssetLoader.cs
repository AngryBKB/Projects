using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Framework.Core
{
    public abstract partial class AssetLoader
    {
        private bool initialized;
        private readonly AssetsMode mode;

        protected readonly AssetsManifest assetsManifest = new AssetsManifest();

        protected readonly Dictionary<int, Dictionary<string, Asset>> allAssets = new Dictionary<int, Dictionary<string, Asset>>(2)
        {
            { AssetMode_Asset, new Dictionary<string, Asset>(64) },
            { AssetMode_AssetWithSubAssets, new Dictionary<string, Asset>(64) }
        };

        protected readonly List<Asset> loadingAssets = new List<Asset>(16);

        public const int AssetMode_Asset = 1;
        public const int AssetMode_AssetWithSubAssets = 2;

#if UNITY_EDITOR
        public abstract AssetLoaderType loaderType { get; }
        public string rootPath;
#endif
        
        public AssetLoader(AssetsMode mode)
        {
            this.mode = mode;
        }
        
        public virtual InitializeOperation InitializeAsync(AssetOperation.Context context)
        {
            var operation = new InitializeOperation(context);
            operation.OnComplete += _ =>
            {
                if (!operation.isError)
                {
                    initialized = true;
                }
            };
            
            return operation;
        }
        
        public AssetsMode GetMode()
        {
            return mode;
        }
        
        internal virtual bool CheckAssetsReference()
        {
            return true;
        }
        
        public virtual Asset LoadAsset(string path, Type type, bool async)
        {
            return null;
        }

        public virtual Asset LoadAssetWithSubAssets(string path, Type type, bool async)
        {
            return null;
        }

        public virtual Asset LoadWeb(string path, Type type)
        {
            var assets = allAssets[AssetMode_Asset];
            if (!assets.TryGetValue(path, out var asset))
            {
                asset = new WebAsset(path, type);
#if UNITY_EDITOR
                asset.rootPath = rootPath;
#endif
                assets.Add(path, asset);
                AddToLoadingAsset(asset);
            }

            asset.Retain();
            asset.Load(true);
            return asset;
        }

        public virtual Asset LoadScene(string path)
        {
            return null;
        }

        protected void AddToLoadingAsset(Asset asset)
        {
            foreach (var a in loadingAssets)
            {
                if (a.key == asset.key)
                {
                    return;
                }
            }

            loadingAssets.Add(asset);
        }

        public void DeleteDownloadAssets()
        {
            IOUtility.ClearDirectory(GetAssetDownloadPath());
        }

        public void DeleteDownloadAssets(string[] deleteAssets)
        {
            if (deleteAssets == null)
            {
                return;
            }

            var length = deleteAssets.Length;
            if (length == 0)
            {
                return;
            }
            
            var downloadPath = GetAssetDownloadPath();
            for (var i = 0; i < length; i++)
            {
                var asset = deleteAssets[i];
                IOUtility.DeleteFile(PathUtility.Combine(downloadPath, asset), true);
            }
        }
        
        protected Asset CreateEmptyAsset(string path, Type type)
        {
            var empty = Asset.Empty(path, type);
#if UNITY_EDITOR
            empty.rootPath = rootPath;
#endif
            return empty;
        }

        public virtual string GetAssetLoadName(string asset)
        {
            return "";
        }

        public virtual string GetVersion()
        {
            return assetsManifest.GetVersion();
        }

        public virtual string GetAssetDownloadUrl()
        {
            return assetsManifest.GetDownloadUrl();
        }

        public virtual string GetAssetDownloadUrl(string asset)
        {
            return PathUtility.Combine(assetsManifest.GetDownloadUrl(), asset);
        }
        
        public virtual string GetAssetLoadPath()
        {
            return "";
        }

        public virtual string GetAssetLoadPath(string asset)
        {
            return "";
        }

        public virtual string GetAssetDownloadPath()
        {
            return assetsManifest.GetDownloadPath();
        }
        
        public virtual string GetAssetDownloadPath(string asset)
        {
            return PathUtility.Combine(assetsManifest.GetDownloadPath(), asset);
        }
        
        public virtual string GetAssetDownloadTempPath(string asset)
        {
            return PathUtility.Combine(assetsManifest.GetDownloadTempPath(), asset);
        }

        public virtual AsyncOperation UnloadUnusedAssets()
        {
            UnloadAllAssets();

            var operation = Resources.UnloadUnusedAssets();
            //GC.Collect();
            return operation;
        }

        protected virtual void UnloadAllAssets()
        {
            foreach (var allAsset in allAssets.Values)
            {
                var assets = allAsset.Values.Where(asset => !asset.inUse).ToArray();
                foreach (var asset in assets)
                {
                    allAsset.Remove(asset.key);
                    asset.Dispose();
                }
            }
        }

        public virtual void Update()
        {
            if (!initialized || loadingAssets.Count == 0)
            {
                return;
            }

            for (var i = 0; i < loadingAssets.Count; i++)
            {
                var asset = loadingAssets[i];
                if (!asset.Update())
                {
                    loadingAssets.RemoveAt(i);
                    i -= 1;
                }
            }
        }
        
        protected static string GetAssetKey(string name, Type type)
        {
            return StringUtility.Format("{0}[{1}]", name, type.Name);
        }
        
#if UNITY_EDITOR
        public virtual void ToString(System.Text.StringBuilder builder)
        {
            
        }
#endif

        public virtual void Dispose()
        {
            allAssets.Clear();
            loadingAssets.Clear();
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public virtual AssetsDebuggerData CreateAssetsDebuggerAssetData()
        {
            return null;
        }
#endif
    }
}