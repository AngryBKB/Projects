using System;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
    internal class UnityResourcesLoader : AssetLoader {
        public override T LoadAsset<T>(string path) {
            return Resources.Load<T>(path);
        }

        public override void LoadAssetAsync<T>(string path, Callback<Object> onLoadedAsset) {
            if (onLoadedAsset == null) {
                return;
            }

            var request = Resources.LoadAsync<T>(path);
            request.completed += _ => onLoadedAsset.SafeInvoke(request.asset);
        }

        public override T LoadSubAsset<T>(string path, string subAssetName) {
            var assets = Resources.LoadAll<T>(path);
            return assets.FirstOrDefault(obj => obj.name == subAssetName);
        }

        public override void LoadSubAssetAsync<T>(string path, string subAssetName, Callback<Object> onLoadedSubAsset) {
            if (onLoadedSubAsset == null) {
                return;
            }

            var asset = LoadSubAsset<T>(path, subAssetName);
            onLoadedSubAsset.SafeInvoke(asset);
        }

        public override T[] LoadWithSubAssets<T>(string path) {
            return Resources.LoadAll<T>(path);
        }

        public override void LoadWithSubAssetsAsync<T>(string path, Callback<Object[]> onLoadedWithSubAssets) {
            if (onLoadedWithSubAssets == null) {
                return;
            }

            var assets = LoadWithSubAssets<T>(path);
            onLoadedWithSubAssets.SafeInvoke(Array.ConvertAll(assets, asset => asset as Object));
        }

        public override void UnloadAsset(Object obj) {

        }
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