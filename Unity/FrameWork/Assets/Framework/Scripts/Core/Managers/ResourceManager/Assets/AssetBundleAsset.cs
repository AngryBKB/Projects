using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
    public class AssetBundleAsset : Asset {
        private AssetBundleFile file;
        private List<AssetBundleFile> dependencyFiles = new List<AssetBundleFile>();
        
        private AssetBundleRequest assetRequest;

        public Callback<Asset> onComplete;

        // internal AssetBundleAsset(AssetBundleFile file, Object[] assets) : base(assets) {
        //     this.file = file;
        // }

        internal static AssetBundleAsset Default() {
            return new AssetBundleAsset();
        }

        internal AssetBundleAsset() : base(null) {
            m_IsDone = true;
        }

        internal AssetBundleAsset(string name, AssetBundleFile file, List<AssetBundleFile> dependencyFiles, Callback<Asset> onComplete = null) : base(null) {
            this.name = name;
            this.file = file;
            this.dependencyFiles = dependencyFiles;

            if (onComplete != null) {
                this.onComplete += onComplete;
            }
        }

        internal void Load(bool async = false) {
            file.LoadFile(async);
            foreach (var assetBundleFile in dependencyFiles) {
                assetBundleFile.LoadFile(async);
            }

            if (!async) {
                var assets = assetRequest == null ? file.assetBundle.LoadAssetWithSubAssets(name) : assetRequest.allAssets;
                OnAssetsLoaded(assets);
            }
        }

        public override bool Update() {
            if (m_IsDone) {
                return false;
            }

            if (assetRequest == null) {
                if (!file.isReady) {
                    return true;
                }

                foreach (var assetBundleFile in dependencyFiles) {
                    if (!assetBundleFile.isReady) {
                        return true;
                    }
                }

                assetRequest = file.assetBundle.LoadAssetWithSubAssetsAsync(name);
            }

            if (!assetRequest.isDone) {
                return true;
            }
            
            OnAssetsLoaded(assetRequest.allAssets);
            return false;
        }

        private void OnAssetsLoaded(Object[] assets) {
            asset = assets[0];
            for (var i = 1; i < assets.Length; i++) {
                subAssets.Add(assets[i].name, assets[i]);
            }
            
            onComplete.SafeInvoke(this);
            assetRequest = null;
            onComplete = null;
            m_IsDone = true;
        }

        public override void Dispose() {
            file.Release();
            foreach (var assetBundleFile in dependencyFiles) {
                assetBundleFile.Release();
            }

            onComplete = null;
            base.Dispose();
        }
    }
}