using UnityEngine;

namespace Framework.Core {
    internal class AssetBundleInfo : RefCounter {
        public string assetBundleName { get; private set; }
        
        public AssetBundle assetBundle { get; private set; }

        protected override void OnSpawn(params object[] args) {
            assetBundleName = (string) args[0];
            assetBundle = (AssetBundle) args[1];
        }

        protected override void OnUnspawn() {
            assetBundleName = "";
            assetBundle = null;
            
            base.OnUnspawn();
        }

        private AssetBundleInfo() {
            
        }

        protected override void OnZeroReference() {
            assetBundle.Unload(true);
        }
    }
}