using System;
using UnityEngine;
using Object = UnityEngine.Object;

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

        private enum State
        {
            None,
            Initializing,
            Initialized,
        }

        private State state = State.None;
        private AssetLoader loader;
        private OperationRunner operationRunner;

        public static Assets current { get; private set; }

        private void Awake()
        {
            if (current != null)
            {
                throw new Exception("Assets instance is already set!");
            }
            
            current = this;
        }

        public AssetsMode GetMode()
        {
            return mode;
        }

        public Operation InitializeAsync()
        {
            if (state != State.None)
            {
                throw new Exception("The assets is being initialized or has already been initialized!");
            }

            state = State.Initializing;
            AssetLoader assetLoader = null;
#if UNITY_EDITOR
            switch (loaderType)
            {
                case AssetLoaderType.AssetDatabase:
                    assetLoader = new AssetDatabaseLoader(mode);
                    break;
                case AssetLoaderType.AssetBundle:
                    assetLoader = new AssetBundleLoader(mode);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
#else
            assetLoader = new AssetBundleLoader(mode);
#endif
            
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            gameObject.AddComponent<AssetsDebugger>();
#endif

            operationRunner = gameObject.RequireComponent<OperationRunner>();
            
            var operation = InitializeLoaderAsync(assetLoader);
            return operation;
        }

        public AssetLoader.AssetOperation.Context CreateAssetOperationContext()
        {
            return AssetLoader.AssetOperation.Context.Create(loader);
        }
        
        public AssetLoader.AssetOperation InitializeLoaderAsync(AssetLoader assetLoader)
        {
            var context = AssetLoader.AssetOperation.Context.Create(assetLoader);
            var operation = new AssetLoader.InitializeOperation(context);
            operation.onComplete += op =>
            {
                if (!op.isError)
                {
                    loader = context.loader;
                    state = State.Initialized;
                }
                else
                {
                    state = State.None;
                }
            };

            operationRunner.Run(operation);
            return operation;
        }

        public AssetLoader.AssetOperation CheckCatalogAsync(AssetLoader.AssetOperation.Context context)
        {
            var operation = new AssetLoader.CheckCatalogOperation(context);
            operationRunner.Run(operation);
            return operation;
        }

        public AssetLoader.AssetOperation UpdateCatalogAsync(AssetLoader.AssetOperation.Context context)
        {
            var operation = new AssetLoader.UpdateCatalogOperation(context);
            operationRunner.Run(operation);
            return operation;
        }

        public AssetLoader.AssetOperation PostDownloadAssetAsync(AssetLoader.AssetOperation.Context context)
        {
            var operation = new AssetLoader.PostDownloadOperation(context);
            operationRunner.Run(operation);
            return operation;
        }

        public AssetLoader.AssetOperation DownloadAssetAsync(AssetLoader.AssetOperation.Context context, int maxDownloadCount = 3, int maxTryCount = 3)
        {
            var operation = new AssetLoader.DownloadOperation(context, maxDownloadCount, maxTryCount);
            operationRunner.Run(operation);
            return operation;
        }

        public bool HasAsset(string path)
        {
            return loader.HasAsset(path);
        }
        
        public Asset LoadAsset(string path)
        {
            return loader.LoadAsset(path, typeof(Object), false);
        }

        public Asset LoadAsset(string path, Type type)
        {
            return loader.LoadAsset(path, type, false);
        }
        
        public Asset LoadAsset<T>(string path) where T : Object
        {
            return loader.LoadAsset(path, typeof(T), false);
        }
        
        public Asset LoadAssetAsync(string path)
        {
            return loader.LoadAsset(path, typeof(Object), true);
        }
        
        public Asset LoadAssetAsync(string path, Type type)
        {
            return loader.LoadAsset(path, type, true);
        }
        
        public Asset LoadAssetAsync<T>(string path) where T : Object
        {
            return loader.LoadAsset(path, typeof(T), true);
        }
        
        public Asset LoadAssetWithSubAssets(string path)
        {
            return loader.LoadAssetWithSubAssets(path, typeof(Object), false);
        }

        public Asset LoadAssetWithSubAssets(string path, Type type)
        {
            return loader.LoadAssetWithSubAssets(path, type, false);
        }
        
        public Asset LoadAssetWithSubAssets<T>(string path) where T : Object
        {
            return loader.LoadAssetWithSubAssets(path, typeof(T), false);
        }
        
        public Asset LoadAssetWithSubAssetsAsync(string path)
        {
            return loader.LoadAssetWithSubAssets(path, typeof(Object), true);
        }

        public Asset LoadAssetWithSubAssetsAsync(string path, Type type)
        {
            return loader.LoadAssetWithSubAssets(path, type, true);
        }
        
        public Asset LoadAssetWithSubAssetsAsync<T>(string path) where T : Object
        {
            return loader.LoadAssetWithSubAssets(path, typeof(T), true);
        }

        public Asset LoadWeb<T>(string path) where T : Object
        {
            return loader.LoadWeb(path, typeof(T));
        }
        
        public Asset LoadWeb(string path, Type type)
        {
            return loader.LoadWeb(path, type);
        }

        public Asset LoadScene(string path)
        {
            return loader.LoadScene(path);
        }

        public AsyncOperation UnloadScene(string path)
        {
            return loader.UnloadScene(path);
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

        public string GetAssetLoadPath()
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
            return loader.UnloadUnusedAssets();
        }

        private void Update()
        {
            if (state == State.Initialized)
            {
                loader.Update();
            }
        }

        public void Dispose()
        {
            if (operationRunner != null)
            {
                operationRunner.Dispose();
            }
            
            if (loader != null)
            {
                loader.Dispose();
                loader = null;
            }

            state = State.None;
            current = null;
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
        public AssetLoaderType GetLoaderType()
        {
            return loaderType;
        }
        
        public void ToString(System.Text.StringBuilder builder)
        {
            if (loader != null)
            {
                loader.ToString(builder);
            }
        }
#endif
    }
}