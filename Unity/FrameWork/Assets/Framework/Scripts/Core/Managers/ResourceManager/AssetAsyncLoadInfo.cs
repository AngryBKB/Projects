using System;

using Object = UnityEngine.Object;

namespace Framework.Core {
    internal class AssetAsyncLoadInfo : ReusableClass {
        public string assetName;

        public int main;

        public Type type;
        
        public Callback<Object> onLoadedAsset;
        public Callback<Object[]> onLoadedWithSubAssets;

        private AssetAsyncLoadInfo() {
            
        }

        protected override void OnSpawn(params object[] args) {
            assetName = (string) args[0];
            main = (int) args[1];
            type = (Type) args[2];
            onLoadedAsset = (Callback<Object>) args[3];
            onLoadedWithSubAssets = (Callback<Object[]>) args[4];
        }

        protected override void OnUnspawn() {
            assetName = "";
            main = -1;
            type = null;
            onLoadedAsset = null;
            onLoadedWithSubAssets = null;
        }
    }
}