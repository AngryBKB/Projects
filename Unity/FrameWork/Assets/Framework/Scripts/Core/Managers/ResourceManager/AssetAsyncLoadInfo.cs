using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
    internal class AssetAsyncLoadInfo {
        public readonly Type type;
        public readonly string assetName;
        public readonly Callback<Asset> onLoadedAsset;

        public AssetAsyncLoadInfo(string assetName, Type type, Callback<Asset> onLoadedAsset) {
            this.type = type;
            this.assetName = assetName;
            this.onLoadedAsset = onLoadedAsset;
        }
    }
}