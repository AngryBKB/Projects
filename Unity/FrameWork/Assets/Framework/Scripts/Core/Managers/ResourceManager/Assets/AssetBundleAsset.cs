using UnityEngine;
using System.Collections.Generic;
using Object = UnityEngine.Object;

namespace Framework.Core {
    public class AssetBundleAsset : Asset {
        private List<AssetBundleFile> files;

        private AssetBundleRequest assetRequest;


        internal static AssetBundleAsset Default() {
            var asset = new AssetBundleAsset {isDone = true};
            asset.Retain();
            return asset;
        }

        internal AssetBundleAsset() {
            
        }

        internal AssetBundleAsset(string name, List<AssetBundleFile> files) {
            this.name = name;
            this.files = files;
        }

        internal void Load(bool async = false) {
            if (isDone) {
                return;
            }
            
            foreach (var file in files) {
                file.LoadFile(async);
            }

            if (!async) {
                var assets = assetRequest == null ? files[0].assetBundle.LoadAssetWithSubAssets(name) : assetRequest.allAssets;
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

                assetRequest = files[0].assetBundle.LoadAssetWithSubAssetsAsync(name);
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
            onComplete = null;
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