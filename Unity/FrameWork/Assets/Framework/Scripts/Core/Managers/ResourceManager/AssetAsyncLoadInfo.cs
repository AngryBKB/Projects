using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
    internal class AssetAsyncLoadInfo {
        public string assetName;

        //public int main;
        
        public Type type;

        public AssetBundleRequest request;
        
        public Callback<Asset> onLoadedAsset;
        // public Callback<Object[]> onLoadedWithSubAssets;

        public AssetAsyncLoadInfo(string assetName, Type type, Callback<Asset> onLoadedAsset) {
            this.assetName = assetName;
            this.type = type;
            this.onLoadedAsset = onLoadedAsset;
        }

        // protected override void OnSpawn(params object[] args) {
        //     assetName = (string) args[0];
        //     //main = (int) args[1];
        //     type = (Type) args[1];
        //     onLoadedAsset = (Callback<Asset>) args[2];
        //     // onLoadedWithSubAssets = (Callback<Object[]>) args[4];
        // }

        // protected override void OnUnspawn() {
        //     assetName = "";
        //     //main = -1;
        //     type = null;
        //     onLoadedAsset = null;
        //     // onLoadedWithSubAssets = null;
        // }
    }
}