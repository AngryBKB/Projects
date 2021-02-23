using System.Linq;
using UnityEngine;
using System.Collections.Generic;
using Object = UnityEngine.Object;

namespace Framework.Core {
    internal class UnityResourcesLoader : AssetLoader
    {
        private readonly Dictionary<string, ResourcesAsset> allAssets = new Dictionary<string, ResourcesAsset>();
        private readonly Dictionary<string, ResourcesAsset> loadingAssets = new Dictionary<string, ResourcesAsset>();
        
        public override void Update() {
            if (loadingAssets.Count == 0) {
                return;
            }
            
            foreach (var key in loadingAssets.Keys.ToArray()) {
                var file = loadingAssets[key];
                if (!file.Update()) {
                    loadingAssets.Remove(key);
                }
            }
        }
        
        public override Asset LoadAsset(string path) {
            return Load(path);
        }
        
        public override Asset LoadAssetAsync(string path) {
            var asset = Load(path, true);
            if (!asset.isDone) {
                loadingAssets[asset.name] = asset;
            }
            
            return asset;
        }
        
        private ResourcesAsset Load(string path, bool async = false) {
            if (!allAssets.TryGetValue(path, out var asset)) {
                asset = new ResourcesAsset(path);
                allAssets.Add(path, asset);
            }
            
            asset.Retain();
            asset.Load(async);
            return asset;
        }

        public override AsyncOperation UnloadUnusedAssets() {
            var temps = new List<string>();
            foreach (var asset in allAssets.Values) {
                if (!asset.inUse) {
                    asset.Dispose();
                    temps.Add(asset.name);
                }
            }

            foreach (var temp in temps) {
                allAssets.Remove(temp);
            }
            
            return base.UnloadUnusedAssets();
        }

        public override void Dispose() {
            allAssets.Clear();
            loadingAssets.Clear();
            base.Dispose();
        }
#if UNITY_EDITOR
        public override string ToString() {
            var builder = new System.Text.StringBuilder();
            builder.AppendLine($"[Resources Loader]------------------------------------------");

            builder.AppendLine($"all Resources Assets({allAssets.Count}):");
            foreach (var asset in allAssets.Values) {
                builder.AppendLine($"{asset}");
            }

            return builder.ToString().TrimEnd('\n', '\r');
        }
#endif
    }
}
