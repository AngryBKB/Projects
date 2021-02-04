using System;
using System.Linq;
using UnityEngine;
using System.Collections.Generic;
using Object = UnityEngine.Object;

namespace Framework.Core {
    public class AssetBundleFile : RefCounter {
        public string assetBundleName { get; private set; }

        private AssetBundle assetBundle;
        private AssetBundleCreateRequest createRequest;

        public readonly List<AssetBundleFile> dependencies = new List<AssetBundleFile>();
        private readonly Dictionary<string, AssetBundleAsset> allAssets = new Dictionary<string, AssetBundleAsset>();
        private readonly Dictionary<string, AssetBundleRequest> loadingAssets = new Dictionary<string, AssetBundleRequest>();

        private static readonly Dictionary<string, List<AssetAsyncLoadInfo>> loadAsyncInfos = new Dictionary<string, List<AssetAsyncLoadInfo>>();

        private bool m_IsReady;
        internal bool isReady {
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
                
                return m_IsReady = true;
            }
        }

        public override bool inUse {
            get
            {
                if (base.inUse || loadingAssets.Count > 0)
                {
                    return true;
                }

                foreach (var asset in allAssets.Values)
                {
                    if (asset.inUse)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        internal static void Init() {
            loadAsyncInfos.Clear();
        }

        internal static void Clear() {
            loadAsyncInfos.Clear();
        }

        internal AssetBundleFile(string assetBundleName) {
            this.assetBundleName = assetBundleName;
        }
        
        internal bool Update() {
            if (!isReady) {
                return true;
            }

            var temps = new List<string>();
            foreach (var key in loadingAssets.Keys.ToArray()) {
                var request = loadingAssets[key];
                if (request == null) {
                    request = assetBundle.LoadAssetWithSubAssetsAsync(key);
                    loadingAssets[key] = request;
                }

                if (request.isDone) {
                    temps.Add(key);
                }
            }

            foreach (var temp in temps) {
                var request = loadingAssets[temp];
                OnLoadedAsset(temp, request.allAssets);
            }
            
            return loadingAssets.Count > 0;
        }

        private void LoadFile(bool async) {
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
                }
            }
            else {
                foreach (var dependency in dependencies) {
                    dependency.LoadFile(false);
                }
                
                if (createRequest != null) {
                    assetBundle = createRequest.assetBundle;
                    createRequest = null;
                }
                else {
                    assetBundle = AssetBundle.LoadFromFile(AssetBundleLoader.GetAssetBundlePath(assetBundleName));
                }
                
                m_IsReady = true;
            }
        }

        internal Asset LoadAsset(string assetName, Type type) {
            LoadFile(false);
            if (!allAssets.TryGetValue(assetName, out var asset)){
                var assets = assetBundle.LoadAssetWithSubAssets(assetName);
                asset = OnLoadedAsset(assetName, assets);
            }

            if (asset == null || !type.IsInstanceOfType(asset.asset)) {
                return null;
            }

            asset.Retain();
            return asset;
        }

        internal void LoadAssetAsync(string assetName, Type type, Callback<Asset> onLoadedAsset)
        {
            AddToLoadAsync(assetName, type, onLoadedAsset);
            
            LoadFile(true);
            if (loadingAssets.TryGetValue(assetName, out var assetRequest)) {
                return;
            }

            if (m_IsReady) {
                assetRequest = assetBundle.LoadAssetAsync(assetName);
            }
            
            loadingAssets.Add(assetName, assetRequest);
        }

        private static void AddToLoadAsync(string assetName, Type type, Callback<Asset> onLoadedAsset)
        {
            if (!loadAsyncInfos.TryGetValue(assetName, out var asyncInfos)) {
                asyncInfos = new List<AssetAsyncLoadInfo>();
                loadAsyncInfos.Add(assetName, asyncInfos);
            }

            var info = new AssetAsyncLoadInfo(assetName, type, onLoadedAsset);
            asyncInfos.Add(info);
        }
        
        private AssetBundleAsset OnLoadedAsset(string assetName, Object[] assets) {
            if (!allAssets.TryGetValue(assetName, out var asset)) {
                if (assets.Length > 0)
                {
                    asset = new AssetBundleAsset(this, assets);
                    allAssets.Add(assetName, asset);
                }
            }

            if (loadingAssets.Remove(assetName)) {
                OnLoadedAssetAsync(assetName, asset);
            }
            
            return asset;
        }
        
        private static void OnLoadedAssetAsync(string assetName, Asset asset) {
            if (!loadAsyncInfos.TryGetValue(assetName, out var asyncInfos)) {
                return;
            }

            loadAsyncInfos.Remove(assetName);
            if (asset != null) {
                foreach (var info in asyncInfos) {
                    if (info.type.IsInstanceOfType(asset.asset)) {
                        asset.Retain();
                        info.onLoadedAsset.SafeInvoke(asset);
                    }
                    else {
                        info.onLoadedAsset.SafeInvoke(null);
                    }
                }
            }
            else {
                foreach (var info in asyncInfos) {
                    info.onLoadedAsset.SafeInvoke(null);
                }
            }
        }

        public override void Dispose() {
            foreach (var dependency in dependencies) {
                dependency.Release();
            }

            foreach (var asset in allAssets.Values) {
                asset.Dispose();
            }
            
            assetBundle.Unload(true);
            
            m_IsReady = false;
            assetBundle = null;
            createRequest = null;
            assetBundleName = "";
            dependencies.Clear();
            allAssets.Clear();
            loadingAssets.Clear();
        }

#if UNITY_EDITOR
        public override string ToString() {
            return $"name:{assetBundleName}   ref:{refCount}   loaded:{allAssets.Count}   loading:{loadingAssets.Count}";
        }
#endif
    }
}