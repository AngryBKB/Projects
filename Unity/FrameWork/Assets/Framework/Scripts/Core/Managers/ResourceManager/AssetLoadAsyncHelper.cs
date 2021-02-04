using System;
using System.Collections.Generic;

namespace Framework.Core {
    internal class AssetAsyncLoadInfo {
        public readonly Type type;
        public readonly Callback<Asset> onLoadedAsset;

        public AssetAsyncLoadInfo(Type type, Callback<Asset> onLoadedAsset) {
            this.type = type;
            this.onLoadedAsset = onLoadedAsset;
        }
    }
    
    internal static class AssetLoadAsyncHelper {
        private static readonly Dictionary<string, List<AssetAsyncLoadInfo>> loadAsyncInfos = new Dictionary<string, List<AssetAsyncLoadInfo>>();

        public static void Init() {
            loadAsyncInfos.Clear();
        }
        
        public static void AddToLoadAsync(string assetName, Type type, Callback<Asset> onLoadedAsset)
        {
            if (!loadAsyncInfos.TryGetValue(assetName, out var asyncInfos)) {
                asyncInfos = new List<AssetAsyncLoadInfo>();
                loadAsyncInfos.Add(assetName, asyncInfos);
            }

            var info = new AssetAsyncLoadInfo(type, onLoadedAsset);
            asyncInfos.Add(info);
        }
        
        public static void OnLoadedAssetAsync(string assetName, Asset asset) {
            if (!loadAsyncInfos.TryGetValue(assetName, out var asyncInfos)) {
                return;
            }

            loadAsyncInfos.Remove(assetName);
            if (asset != null) {
                foreach (var info in asyncInfos) {
                    if (info.type.IsInstanceOfType(asset.asset)) {
                        asset.Retain();
                        info.onLoadedAsset.SafeInvoke(asset);
                    }
                    else {
                        info.onLoadedAsset.SafeInvoke(null);
                    }
                }
            }
            else {
                foreach (var info in asyncInfos) {
                    info.onLoadedAsset.SafeInvoke(null);
                }
            }
        }
    }
}