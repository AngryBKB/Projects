using System;
using System.Linq;
using UnityEngine;
using System.Collections.Generic;
using Object = UnityEngine.Object;

namespace Framework.Core {
    public class AssetBundleFile : RefCounter {
        public string assetBundleName { get; private set; }

        public AssetBundle assetBundle;
        private AssetBundleCreateRequest createRequest;

        //public readonly List<AssetBundleFile> dependencies = new List<AssetBundleFile>();
        //private readonly Dictionary<string, AssetBundleAsset> allAssets = new Dictionary<string, AssetBundleAsset>();
        //private readonly Dictionary<string, AssetBundleRequest> loadingAssets = new Dictionary<string, AssetBundleRequest>();

        private bool m_IsReady;
        internal bool isReady {
            get {
                if (m_IsReady) {
                    return true;
                }

                if (!createRequest.isDone) {
                    return false;
                }
                
                assetBundle = createRequest.assetBundle;
                createRequest = null;
                return m_IsReady = true;
            }
        }

        internal AssetBundleFile(string assetBundleName) {
            this.assetBundleName = assetBundleName;
        }

        internal void LoadFile(bool async) {
            if (m_IsReady) {
                return;
            }

            if (async) {
                if (createRequest == null) {
                    createRequest = AssetBundle.LoadFromFileAsync(AssetBundleLoader.GetAssetBundlePath(assetBundleName));
                }
            }
            else {
                if (createRequest == null) {
                    assetBundle = AssetBundle.LoadFromFile(AssetBundleLoader.GetAssetBundlePath(assetBundleName));
                }
                else {
                    assetBundle = createRequest.assetBundle;
                    createRequest = null;
                }
                
                m_IsReady = true;
            }
        }

        internal Asset LoadAsset(string assetName, Type type) {
            LoadFile(false);
            if (!allAssets.TryGetValue(assetName, out var asset)) {
                var assets = assetBundle.LoadAssetWithSubAssets(assetName);
                asset = OnLoadedAsset(assetName, assets);
            }

            if (asset == null || !type.IsInstanceOfType(asset.asset)) {
                return null;
            }

            asset.Retain();
            return asset;
        }

        internal void LoadAssetAsync(string assetName, Type type, Callback<Asset> onLoadedAsset) {
            AssetLoadAsyncHelper.AddToLoadAsync(assetName, type, onLoadedAsset);
            
            LoadFile(true);
            if (loadingAssets.TryGetValue(assetName, out var assetRequest)) {
                return;
            }

            if (m_IsReady) {
                assetRequest = assetBundle.LoadAssetAsync(assetName);
            }
            
            loadingAssets.Add(assetName, assetRequest);
        }

        private AssetBundleAsset OnLoadedAsset(string assetName, Object[] assets) {
            if (!allAssets.TryGetValue(assetName, out var asset) && assets.Length > 0) {
                asset = new AssetBundleAsset(this, assets);
                allAssets.Add(assetName, asset);
            }

            if (loadingAssets.Remove(assetName)) {
                AssetLoadAsyncHelper.OnLoadedAssetAsync(assetName, asset);
            }
            
            return asset;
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
            allAssets.Clear();
            dependencies.Clear();
            loadingAssets.Clear();
        }

#if UNITY_EDITOR
        public override string ToString() {
            return $"name:{assetBundleName}   ref:{refCount}   loaded:{allAssets.Count}   loading:{loadingAssets.Count}";
        }
#endif
    }
}