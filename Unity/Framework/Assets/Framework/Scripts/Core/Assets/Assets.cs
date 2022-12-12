using System;
using UnityEngine;

namespace Framework.Core
{
    public sealed class Assets : MonoBehaviour
    {
        [SerializeField]
        private AssetsMode mode;
        
#if UNITY_EDITOR
        [Space]
        public AssetLoaderType loaderType;
        public bool deleteDownloadAssets;
        //public bool checkUpdateAssets;
#endif

        private AssetLoader loader;

        public AssetsMode GetMode()
        {
            return mode;
        }

        public Operation InitializeAsync()
        {
            if (loader != null)
            {
                throw new Exception("The assets is being initialized or has already been initialized!");
            }
            
#if UNITY_EDITOR
            switch (loaderType)
            {
                case AssetLoaderType.AssetDatabase:
                    loader = new AssetDatabaseLoader();
                    break;
                case AssetLoaderType.AssetBundle:
                    loader = new AssetBundleLoader();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
#else
            loader = new AssetBundleLoader();
#endif
            var operation = loader.InitializeAsync();
            operation.OnComplete += _ =>
            {
                if (operation.isError)
                {
                    loader = null;
                }
#if UNITY_EDITOR
                else if (deleteDownloadAssets)
                {
                    DeleteDownloadAssets();
                }
#endif
            };

            StartCoroutine(operation.Run());
            return operation;
        }

        public Operation CheckCatalogAsync()
        {
            var operation = loader.CheckCatalogAsync();
            StartCoroutine(operation.Run());
            return operation;
        }

        public Operation UpdateCatalogAsync(Operation operation)
        {
            if (!(operation is AssetLoader.CheckCatalogOperation checkCatalogOperation))
            {
                return null;
            }
            
            var updateCatalogOperation = loader.UpdateCatalogAsync(checkCatalogOperation.assetsCatalog);
            StartCoroutine(updateCatalogOperation.Run());
            return updateCatalogOperation;
        }

        public Operation PostDownloadAssetAsync(Operation operation)
        {
            if (!(operation is AssetLoader.UpdateCatalogOperation updateCatalogOperation))
            {
                return null;
            }

            var postDownloadOperation = loader.PostDownloadAssetAsync(updateCatalogOperation.deleteAssets);
            StartCoroutine(postDownloadOperation.Run());
            return postDownloadOperation;
        }

        public Operation DownloadAssetAsync(Operation operation, int maxDownloadCount = 3, int maxTryCount = 3)
        {
            if (!(operation is AssetLoader.UpdateCatalogOperation updateCatalogOperation))
            {
                return null;
            }

            var downloadOperation = loader.DownloadAssetAsync(updateCatalogOperation.downloadCatalogs, maxDownloadCount, maxTryCount);
            StartCoroutine(downloadOperation.Run());
            return downloadOperation;
        }

        // public Operation SaveCatalogAsync(Operation operation)
        // {
        //     if (!(operation is AssetLoader.UpdateCatalogOperation updateCatalogOperation))
        //     {
        //         return null;
        //     }
        //
        //     var saveCatalogOperation = loader.SaveCatalogAsync(updateCatalogOperation.assetsCatalog);
        //     StartCoroutine(saveCatalogOperation.Run());
        //     return saveCatalogOperation;
        // }

        public Asset LoadAsset(string path)
        {
            return loader.LoadAsset(path, true);
        }

        public Asset LoadAsset(string path, bool async)
        {
            return loader.LoadAsset(path, async);
        }

        public Asset LoadWeb(string path)
        {
            return loader.LoadWeb(path);
        }

        public Asset LoadScene(string path)
        {
            return loader.LoadScene(path);
        }

        public void DeleteDownloadAssets()
        {
            loader.DeleteDownloadAssets();
        }

        public void DeleteDownloadAssets(string[] deleteAssets)
        {
            loader.DeleteDownloadAssets(deleteAssets);
        }

        public string GetAssetLoadName(string asset)
        {
            return loader.GetAssetLoadName(asset);
        }

        public string GetAssetLoadPath(string asset)
        {
            return loader.GetAssetLoadPath(asset);
        }

        public string GetVersion()
        {
            return loader.GetVersion();
        }
        
        public string GetAssetDownloadUrl()
        {
            return loader.GetAssetDownloadUrl();
        }

        public string GetAssetDownloadUrl(string asset)
        {
            return loader.GetAssetDownloadUrl(asset);
        }

        public string GetAssetDownloadPath()
        {
            return loader.GetAssetDownloadPath();
        }
        
        public string GetAssetDownloadPath(string asset)
        {
            return loader.GetAssetDownloadPath(asset);
        }

        public AsyncOperation UnloadUnusedAssets()
        {
            if (loader != null)
            {
                return loader.UnloadUnusedAssets();
            }

            return null;
        }

        private void Update()
        {
            if (loader != null)
            {
                loader.Update();
            }
        }

        public void Dispose()
        {
            if (loader != null)
            {
                loader.Dispose();
                loader = null;
            }
        }

        private void OnDestroy()
        {
            Dispose();
        }

#if UNITY_EDITOR
        public override string ToString()
        {
            return loader.ToString();
        }
#endif
    }
}