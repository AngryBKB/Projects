using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Framework.Core
{
    internal abstract partial class AssetLoader
    {
        private bool initialized;
        protected readonly AssetsManifest assetsManifest = new AssetsManifest();
        protected readonly Dictionary<string, Asset> allAssets = new Dictionary<string, Asset>(64);
        protected readonly List<Asset> loadingAssets = new List<Asset>(16);

#if UNITY_EDITOR
        public abstract AssetLoaderType loaderType { get; }
        public string rootPath;
#endif
        
        public virtual InitializeOperation InitializeAsync()
        {
            var operation = new InitializeOperation(this);
            operation.OnComplete += _ =>
            {
                if (!operation.isError)
                {
                    initialized = true;
                }
            };
            
            return operation;
        }

        public CheckCatalogOperation CheckCatalogAsync()
        {
            var operation = new CheckCatalogOperation(this);
            return operation;
        }

        public UpdateCatalogOperation UpdateCatalogAsync(AssetsCatalog assetsCatalog)
        {
            var operation = new UpdateCatalogOperation(this, assetsCatalog);
            return operation;
        }

        public PostDownloadOperation PostDownloadAssetAsync(string[] deleteAssets)
        {
            var operation = new PostDownloadOperation(this, deleteAssets);
            return operation;
        }

        public DownloadOperation DownloadAssetAsync(AssetCatalog[] catalogs, int maxDownloadCount, int maxTryCount)
        {
            var operation = new DownloadOperation(this, catalogs, maxDownloadCount, maxTryCount);
            return operation;
        }

        // public SaveCatalogOperation SaveCatalogAsync(AssetsCatalog catalog)
        // {
        //     var operation = new SaveCatalogOperation(this, catalog);
        //     return operation;
        // }

        public virtual Asset LoadAsset(string path, bool async)
        {
            return null;
        }

        public virtual Asset LoadWebAsset(string path)
        {
            if (!allAssets.TryGetValue(path, out var asset))
            {
                asset = new WebAsset(path);
#if UNITY_EDITOR
                asset.rootPath = rootPath;
#endif
                allAssets.Add(path, asset);
                AddToLoadingAsset(asset);
                asset.Load(true);
            }

            asset.Retain();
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
                if (a.name == asset.name)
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
            if (deleteAssets == null || deleteAssets.Length == 0)
            {
                return;
            }
            
            var downloadPath = GetAssetDownloadPath();
            foreach (var asset in deleteAssets)
            {
                IOUtility.DeleteFile($"{downloadPath}/{asset}", true);
            }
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
            return $"{assetsManifest.GetDownloadUrl()}/{asset}";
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
            return $"{assetsManifest.GetDownloadPath()}/{asset}";
        }

        public virtual AsyncOperation UnloadUnusedAssets()
        {
            var assets = allAssets.Values.Where(asset => !asset.inUse).ToList();
            foreach (var asset in assets)
            {
                allAssets.Remove(asset.name);
                asset.Dispose();
            }

            var operation = Resources.UnloadUnusedAssets();
            //GC.Collect();
            return operation;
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
                    --i;
                }
            }
        }

        public virtual void Dispose()
        {
            allAssets.Clear();
            loadingAssets.Clear();
        }
    }
}