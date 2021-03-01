using UnityEngine;

namespace Framework.Core {
    public class AssetBundleAsset : Asset {
        private AssetBundleFile[] files;
        private AssetBundleRequest assetRequest;
        private AssetBundle assetBundle { get { return files[0].assetBundle; } }
        
        internal static AssetBundleAsset Empty(string name) {
            var asset = new AssetBundleAsset(name) {isDone = true, isError = true};
            asset.Retain();
            return asset;
        }

        internal AssetBundleAsset(string name) : base(name) {
            
        }

        internal AssetBundleAsset(string name, AssetBundleFile[] files) : base(name) {
            this.files = files;
        }

        internal override void Load(bool async) {
            if (isDone) {
                return;
            }
            
            foreach (var file in files) {
                file.Load(async);
            }

            if (!async) {
                Object[] assets = null;
                if (assetRequest == null) {
                    if (assetBundle != null) {
                        assets = assetBundle.LoadAssetWithSubAssets(name);
                    }
                }
                else {
                    assets = assetRequest.allAssets;
                }
                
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

                    if (file.isError) {
                        OnAssetsLoaded();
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
            assetRequest = null;
            base.Dispose();
        }
        
#if UNITY_EDITOR
        public override string ToString() {
            var length = PathUtility.EditorResourcePath.Length + 1;
            var temp = name.Substring(length, name.Length - System.IO.Path.GetExtension(name).Length - length);
            return $"name:{temp}   ref:{refCount}   isDone:{isDone}   isError:{isError}";
        }
#endif
    }
}