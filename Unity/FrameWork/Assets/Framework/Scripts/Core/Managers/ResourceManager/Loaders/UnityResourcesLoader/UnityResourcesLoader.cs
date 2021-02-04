using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
    internal class UnityResourcesLoader : AssetLoader
    {
        private readonly Dictionary<string, ResourcesAsset> allAssets = new Dictionary<string, ResourcesAsset>();
        private readonly HashSet<string> loadingAssets = new HashSet<string>();
        
        protected static readonly Dictionary<string, List<AssetAsyncLoadInfo>> loadAsyncInfos = new Dictionary<string, List<AssetAsyncLoadInfo>>();

        public override void Update() {
            if (loadingAssets.Count == 0)
            {
                return;
            }

            foreach (var key in loadingAssets.ToArray()) {
                var assets = Resources.LoadAll(key);
                OnLoadedAsset(key, assets);
            }
        }
        
        public override Asset LoadAsset<T>(string path) {
            if (!allAssets.TryGetValue(path, out var asset)){
                var assets = Resources.LoadAll(path);
                asset = OnLoadedAsset(path, assets);
            }

            if (!(asset?.asset is T)) {
                return null;
            }

            asset.Retain();
            return asset;
        }

        private ResourcesAsset OnLoadedAsset(string path, Object[] assets)
        {
            if (!allAssets.TryGetValue(path, out var asset)) {
                if (assets.Length > 0)
                {
                    asset = new ResourcesAsset(assets);
                    allAssets.Add(path, asset);
                }
            }

            if (loadingAssets.Remove(path)) {
                OnLoadedAssetAsync(path, asset);
            }
            
            return asset;
        }

        public override void LoadAssetAsync<T>(string path, Callback<Asset> onLoadedAsset) {
            if (onLoadedAsset == null) {
                return;
            }
            
            AddToLoadAsync(path, typeof(T), onLoadedAsset);
            loadingAssets.Add(path);
        }
               
        protected static void OnLoadedAssetAsync(string path, Asset asset) {
            if (!loadAsyncInfos.TryGetValue(path, out var asyncInfos)) {
                return;
            }

            loadAsyncInfos.Remove(path);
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
        
        protected static void AddToLoadAsync(string assetName, Type type, Callback<Asset> onLoadedAsset)
        {
            if (!loadAsyncInfos.TryGetValue(assetName, out var asyncInfos)) {
                asyncInfos = new List<AssetAsyncLoadInfo>();
                loadAsyncInfos.Add(assetName, asyncInfos);
            }

            var info = new AssetAsyncLoadInfo(assetName, type, onLoadedAsset);
            asyncInfos.Add(info);
        }

        public override void UnloadUnusedAssets()
        {
            var temps = new List<string>();
            foreach (var asset in allAssets)
            {
                if (!asset.Value.inUse)
                {
                    asset.Value.Dispose();
                    temps.Add(asset.Key);
                }
            }

            foreach (var temp in temps)
            {
                allAssets.Remove(temp);
            }
            
            base.UnloadUnusedAssets();
        }
        
        public override string ToString() {
            var builder = new System.Text.StringBuilder();
            builder.AppendLine($"[Resources Loader]------------------------------------------");

            builder.AppendLine($"all Resources Assets({allAssets.Count}):");
            foreach (var asset in allAssets) {
                builder.AppendLine($"path:{asset.Key}   ref:{asset.Value.refCount}");
            }

            builder.AppendLine($"\nloading Resources Assets({loadingAssets.Count})");
            foreach (var asset in loadingAssets) {
                builder.AppendLine($"path:{asset}");
            }

            return builder.ToString().TrimEnd('\n', '\r');
        }

        // public override T[] LoadWithSubAssets<T>(string path) {
        //     return Resources.LoadAll<T>(path);
        // }
        //
        // public override void LoadWithSubAssetsAsync<T>(string path, Callback<Object[]> onLoadedWithSubAssets) {
        //     if (onLoadedWithSubAssets == null) {
        //         return;
        //     }
        //
        //     var assets = LoadWithSubAssets<T>(path);
        //     onLoadedWithSubAssets.SafeInvoke(Array.ConvertAll(assets, asset => asset as Object));
        // }
    }
}

// using System;
// using System.Collections.Generic;
// using System.IO;
// using UnityEngine;
// using Object = UnityEngine.Object;
//
// namespace Framework.Core {
//     internal class UnityResourcesLoader : AssetLoader {
//         private readonly Dictionary<string, UnityResourcesAsset> allAssets = new Dictionary<string, UnityResourcesAsset>();
//         private readonly Dictionary<int, Asset> assetIdMaps = new Dictionary<int, Asset>();
//
//         public override T LoadAsset<T>(string path) {
//             string assetName = Path.GetFileName(path);
//             if (string.IsNullOrEmpty(assetName)) {
//                 return null;
//             }
//
//             if (allAssets.TryGetValue(assetName, out var asset)) {
//                 if (asset.asset is T result) {
//                     asset.Retain();
//                     assetIdMaps[asset.id] = asset;
//                     return result;
//                 }
//
//                 return null;
//             }
//             else {
//                 var result = Resources.Load<T>(path);
//                 if (result != null) {
//                     asset = PoolManager.Instance.GetClass<UnityResourcesAsset>(result);
//                     asset.Retain();
//                     assetIdMaps[asset.id] = asset;
//                     allAssets.Add(assetName, asset);
//                 }
//
//                 return result;
//             }
//         }
//
//         public override void LoadAssetAsync<T>(string path, Callback<Object> onLoadedAsset) {
//             if (onLoadedAsset == null) {
//                 return;
//             }
//
//             var asset = LoadAsset<T>(path);
//             onLoadedAsset.SafeInvoke(asset);
//         }
//
//         public override T LoadSubAsset<T>(string path, string subAssetName) {
//             var objs = Resources.LoadAll<T>(path);
//             foreach (var obj in objs) {
//                 if (obj.name == subAssetName) {
//                     if (!allAssets.TryGetValue(subAssetName, out var asset)) {
//                         asset = PoolManager.Instance.GetClass<UnityResourcesAsset>(obj);
//                         allAssets.Add(asset.name, asset);
//                     }
//
//                     asset.Retain();
//                     assetIdMaps[asset.id] = asset;
//                     return asset.asset as T;
//                 }
//             }
//
//             return null;
//         }
//
//         public override void LoadSubAssetAsync<T>(string path, string subAssetName, Callback<Object> onLoadedSubAsset) {
//             if (onLoadedSubAsset == null) {
//                 return;
//             }
//
//             var asset = LoadSubAsset<T>(path, subAssetName);
//             onLoadedSubAsset.SafeInvoke(asset);
//         }
//
//         public override T[] LoadWithSubAssets<T>(string path) {
//             var temps = Resources.LoadAll<T>(path);
//
//             foreach (var temp in temps) {
//                 if (!allAssets.TryGetValue(temp.name, out var asset)) {
//                     asset = PoolManager.Instance.GetClass<UnityResourcesAsset>(temp);
//                     allAssets.Add(temp.name, asset);
//                 }
//
//                 asset.Retain();
//                 assetIdMaps[asset.id] = asset;
//             }
//
//             return temps;
//         }
//
//         public override void LoadWithSubAssetsAsync<T>(string path, Callback<Object[]> onLoadedWithSubAssets) {
//             if (onLoadedWithSubAssets == null) {
//                 return;
//             }
//
//             var assets = LoadWithSubAssets<T>(path);
//             onLoadedWithSubAssets.SafeInvoke(Array.ConvertAll(assets, asset => asset as Object));
//         }
//
//         public override void UnloadAsset(Object obj) {
//             if (obj == null) {
//                 return;
//             }
//
//             var id = obj.GetHashCode();
//             string name = obj.name;
//             if (!assetIdMaps.TryGetValue(id, out var asset)) {
//                 return;
//             }
//
//             if (!asset.Release()) {
//                 return;
//             }
//
//             assetIdMaps.Remove(id);
//             allAssets.Remove(name);
//             PoolManager.Instance.ReleaseClass(asset);
//         }
//
//         public override void Dispose() {
//             allAssets.Clear();
//             assetIdMaps.Clear();
//
//             PoolManager.Instance.ReleaseAllClass<UnityResourcesAsset>();
//         }
//
//         public override string ToString() {
//             var builder = new System.Text.StringBuilder();
//             builder.AppendLine("All Resources Assets-----------");
//             foreach (var asset in allAssets.Values) {
//                 builder.AppendLine($"path: {asset.name}   ref: {asset.refCount}");
//             }
//
//             builder.AppendLine("\nAsset ID Maps-----------");
//             foreach (var asset in assetIdMaps.Values) {
//                 builder.AppendLine($"id : {asset.id}   name: {asset.name}");
//             }
//
//             return builder.ToString().TrimEnd('\n', '\r');
//         }
//     }
// }