using System;

using Object = UnityEngine.Object;

namespace Framework.Core {
    internal class AssetAsyncLoadInfo : ReusableClass {
        //public string assetName;
        //public string subAssetName;

        public Type type;
        
        //public string key => assetName + subAssetName;

        public Callback<Object> onLoadedAsset;
        public Callback<Object[]> onLoadedWithSubAssets;

        private AssetAsyncLoadInfo() {
            
        }

        protected override void OnSpawn(params object[] args) {
            type = (Type) args[0];
            onLoadedAsset = (Callback<Object>) args[1];
            onLoadedWithSubAssets = (Callback<Object[]>) args[2];
        }

        protected override void OnUnspawn() {
            type = null;
            onLoadedAsset = null;
            onLoadedWithSubAssets = null;
        }
    }
}