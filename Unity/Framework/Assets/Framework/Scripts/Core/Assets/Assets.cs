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
#endif

        private AssetLoader loader;
        private AssetOperationRunner assetOperationRunner;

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
                    loader = new AssetDatabaseLoader(mode);
                    break;
                case AssetLoaderType.AssetBundle:
                    loader = new AssetBundleLoader(mode);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
#else
            loader = new AssetBundleLoader(mode);
#endif
            var operation = loader.InitializeAsync(CreateAssetOperationConext());
            operation.OnComplete += _ =>
            {
                if (operation.isError)
                {
                    loader = null;
                }
            };
            
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            gameObject.AddComponent<AssetsDebugger>();
#endif

            assetOperationRunner = gameObject.RequireComponent<AssetOperationRunner>();
            assetOperationRunner.Run(operation);
            return operation;
        }

        public AssetLoader.AssetOperation.Context CreateAssetOperationConext()
        {
            return new AssetLoader.AssetOperation.Context(loader);
        }

        public AssetLoader.AssetOperation CheckCatalogAsync(AssetLoader.AssetOperation.Context context)
        {
            var operation = new AssetLoader.CheckCatalogOperation(context);
            assetOperationRunner.Run(operation);
            return operation;
        }

        public AssetLoader.AssetOperation UpdateCatalogAsync(AssetLoader.AssetOperation.Context context)
        {
            var operation = new AssetLoader.UpdateCatalogOperation(context);
            assetOperationRunner.Run(operation);
            return operation;
        }

        public AssetLoader.AssetOperation PostDownloadAssetAsync(AssetLoader.AssetOperation.Context context)
        {
            var operation = new AssetLoader.PostDownloadOperation(context);
            assetOperationRunner.Run(operation);
            return operation;
        }

        public AssetLoader.AssetOperation DownloadAssetAsync(AssetLoader.AssetOperation.Context context, int maxDownloadCount = 3, int maxTryCount = 3)
        {
            var operation = new AssetLoader.DownloadOperation(context, maxDownloadCount, maxTryCount);
            assetOperationRunner.Run(operation);
            return operation;
        }

        public AssetLoader.AssetOperation SaveCatalogAsync(AssetLoader.AssetOperation.Context context)
        {
            var operation = new AssetLoader.SaveCatalogOperation(context);
            assetOperationRunner.Run(operation);
            return operation;
        }

        public Asset LoadAsset(string path, Type type)
        {
            return loader.LoadAsset(path, type, true);
        }

        public Asset LoadAsset(string path, Type type, bool async)
        {
            return loader.LoadAsset(path, type, async);
        }

        public Asset LoadAssetWithSubAssets(string path, Type type)
        {
            return loader.LoadAssetWithSubAssets(path, type, true);
        }

        public Asset LoadWeb(string path, Type type)
        {
            return loader.LoadWeb(path, type);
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

        public string GetAsestLoadPath()
        {
            return loader.GetAssetLoadPath();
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

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        internal AssetsDebuggerData CreateAssetsDebuggerData()
        {
            return loader.CreateAssetsDebuggerAssetData();
        }
#endif

#if UNITY_EDITOR
        public override string ToString()
        {
            return loader.ToString();
        }
#endif
    }
}