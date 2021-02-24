using UnityEngine;
using System.Collections.Generic;

namespace Framework.Core {
    public class AssetBundleAsset : Asset {
        private AssetBundleFile[] files;
        private AssetBundleRequest assetRequest;

        private AssetBundle assetBundle {
            get {
                return files[0].assetBundle;
            }
        }
        
        internal static AssetBundleAsset Default() {
            var asset = new AssetBundleAsset {isDone = true};
            asset.Retain();
            return asset;
        }

        internal AssetBundleAsset() {
            
        }

        internal AssetBundleAsset(string name, AssetBundleFile[] files) {
            this.name = name;
            this.files = files;
        }

        internal void Load(bool async = false) {
            if (isDone) {
                return;
            }
            
            foreach (var file in files) {
                file.Load(async);
            }

            if (!async) {
                var assets = assetRequest == null ? assetBundle.LoadAssetWithSubAssets(name) : assetRequest.allAssets;
                OnAssetsLoaded(assets);
            }
        }

        internal override bool Update() {
            if (isDone) {
                return false;
            }

            if (assetRequest == null) {
                foreach (var file in files) {
                    if (file.Update()) {
                        return true;
                    }
                }

                assetRequest = assetBundle.LoadAssetWithSubAssetsAsync(name);
            }

            if (!assetRequest.isDone) {
                return true;
            }
            
            OnAssetsLoaded(assetRequest.allAssets);
            assetRequest = null;
            return false;
        }

        public override void Dispose() {
            foreach (var file in files) {
                file.Release();
            }

            files = null;
            base.Dispose();
        }
        
#if UNITY_EDITOR
        public override string ToString() {
            var length = PathUtility.EditorResourcePath.Length + 1;
            var temp = name.Substring(length, name.Length - System.IO.Path.GetExtension(name).Length - length);
            return $"name:{temp}   ref:{refCount}   isDone:{isDone}";
        }
#endif
    }
}