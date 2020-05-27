using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
    internal class AssetBundleFile : RefCounterWithEvent {
        public static Callback<string, Asset> onLoadedAssetAsync;
        public static Action<AssetBundleFile> markNeedLoadingAssetFile;

        public string assetBundleName { get; private set; }

        private AssetBundle assetBundle;
        private AssetBundleCreateRequest createRequest;

        public readonly List<AssetBundleFile> dependencies = new List<AssetBundleFile>();
        private readonly Dictionary<string, AssetBundleAsset> loadedAssets = new Dictionary<string, AssetBundleAsset>();
        private readonly Dictionary<string, AssetBundleRequest> loadingAssets = new Dictionary<string, AssetBundleRequest>();
        
        private readonly HashSet<string> loadAssetAsync = new HashSet<string>();

        private bool m_IsReady;
        public bool isReady {
            get {
                if (m_IsReady) {
                    return true;
                }
                
                foreach (var dependency in dependencies) {
                    if (!dependency.isReady) {
                        return false;
                    }
                }

                if (!createRequest.isDone) {
                    return false;
                }

                if (assetBundle == null) {
                    assetBundle = createRequest.assetBundle;
                    createRequest = null;
                }

                OnFileAsyncLoaded();
                m_IsReady = true;
                return true;
            }
        }

        private AssetBundleFile() {
            
        }

        protected override void OnSpawn(params object[] args) {
            assetBundleName = (string) args[0];
        }

        protected override void OnUnspawn() {
            foreach (var dependency in dependencies) {
                dependency.Release();
            }
            
            foreach (var asset in loadedAssets.Values) {
                PoolManager.Instance.ReleaseClass(asset);
            }

            assetBundle.Unload(true);
            
            m_IsReady = false;
            assetBundle = null;
            createRequest = null;
            assetBundleName = "";
            dependencies.Clear();
            loadAssetAsync.Clear();
            loadedAssets.Clear();
            loadingAssets.Clear();
        }

        public void LoadFile(bool async) {
            if (m_IsReady) {
                return;
            }

            if (async) {
                if (createRequest != null) {
                    return;
                }

                createRequest = AssetBundle.LoadFromFileAsync(AssetBundleLoader.GetAssetBundlePath(assetBundleName));
                foreach (var dependency in dependencies) {
                    dependency.LoadFile(true);
                    dependency.Retain();
                }
            }
            else {
                if (createRequest != null) {
                    foreach (var dependency in dependencies) {
                        dependency.LoadFile(false);
                    }

                    assetBundle = createRequest.assetBundle;
                    createRequest = null;
                }
                else {
                    foreach (var dependency in dependencies) {
                        dependency.LoadFile(false);
                        dependency.Retain();
                    }
            
                    assetBundle = AssetBundle.LoadFromFile(AssetBundleLoader.GetAssetBundlePath(assetBundleName));
                }
                
                m_IsReady = true;
            }
        }
        
        private void OnFileAsyncLoaded() {
            foreach (var assetName in loadAssetAsync) {
                var assetRequest = assetBundle.LoadAssetWithSubAssetsAsync(assetName);
                if (assetRequest == null){
                    onLoadedAssetAsync?.Invoke(assetName, null);
                    return;
                }

                loadingAssets.Add(assetName, assetRequest);
                markNeedLoadingAssetFile(this);
            }
        }

        public bool Update() {
            if (!m_IsReady) {
                return false;
            }

            var temps = (from request in loadingAssets where request.Value.isDone select request.Key).ToArray();
            foreach (var temp in temps) {
                var assetRequest = loadingAssets[temp];
                loadingAssets.Remove(temp);

                var asset = PoolManager.Instance.GetClass<AssetBundleAsset>(new object[] { assetRequest.allAssets });
                asset.onRetainOneRef = OnAssetRetainOneRef;
                asset.onReleaseZeroRef = OnAssetReleaseZeroRef;
            
                loadedAssets.Add(temp, asset);
                onLoadedAssetAsync?.Invoke(temp, asset);
            }

            return loadingAssets.Count == 0;
        }
        
        public Asset LoadAsset(string assetName) {
            if (!m_IsReady) {
                LoadFile(false);
            }
            
            if (loadedAssets.TryGetValue(assetName, out var asset)){
                return asset;
            }

            Object[] objects = null;
            if (loadingAssets.TryGetValue(assetName, out var assetRequest)){
                objects = assetRequest.allAssets;
                loadingAssets.Remove(assetName);
            }
            else {
                objects = assetBundle.LoadAssetWithSubAssets(assetName);
            }
                
            asset = PoolManager.Instance.GetClass<AssetBundleAsset>(new object[] { objects });
            asset.onRetainOneRef = OnAssetRetainOneRef;
            asset.onReleaseZeroRef = OnAssetReleaseZeroRef;
            
            if (assetRequest != null) {
                onLoadedAssetAsync?.Invoke(assetName, asset);
            }

            loadedAssets.Add(assetName, asset);
            return asset;
        }

        public void LoadAssetAsync(string assetName) {
            if (loadedAssets.TryGetValue(assetName, out var asset)){
                onLoadedAssetAsync?.Invoke(assetName, asset);
                return;
            }

            if (loadingAssets.TryGetValue(assetName, out var assetRequest)) {
                return;
            }

            if (m_IsReady) {
                assetRequest = assetBundle.LoadAssetAsync(assetName);
                if (assetRequest == null){
                    onLoadedAssetAsync?.Invoke(assetName, null);
                    return;
                }

                loadingAssets.Add(assetName, assetRequest);
                markNeedLoadingAssetFile(this);
            }
            else {
                loadAssetAsync.Add(assetName);
            }
        }

        private void OnAssetRetainOneRef(RefCounter counter) {
            Retain();
        }
        
        private void OnAssetReleaseZeroRef(RefCounter counter) {
            Release();
        }

#if UNITY_EDITOR
        public override string ToString() {
            return $"loaded: {loadedAssets.Count}   loading: {loadingAssets.Count}";
        }
#endif
    }
}