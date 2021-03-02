using System.Linq;
using UnityEngine;

namespace Framework.Core {
    internal class UnityResourcesLoader : AssetLoader {
        public override void Update() {
            if (loadingAssets.Count == 0) {
                return;
            }

            var assets = loadingAssets.Values.Where(asset => !asset.Update()).ToList();
            foreach (var asset in assets) {
                loadingAssets.Remove(asset.name);
            }
        }
        
        public override Asset LoadAsset(string path, bool async) {
            var asset = base.LoadAsset(path, async);
            if (asset != null) {
                return asset;
            }
            
            if (!allAssets.TryGetValue(path, out asset)) {
                asset = new ResourcesAsset(path);
                allAssets.Add(path, asset);

                if (async) {
                    loadingAssets[path] = asset;
                }
            }

            asset.Retain();
            asset.Load(async);
            return asset;
        }

        public override Asset LoadScene(string path) {
            if (!allAssets.TryGetValue(path, out var asset)) {
                asset = new SceneAsset(path, new AssetBundleFile[0]);
                asset.Load(true);
                allAssets.Add(path, asset);
                loadingAssets[path] = asset;
            } 
            
            asset.Retain();
            return asset;
        }

        public override AsyncOperation UnloadUnusedAssets() {
            var assets = allAssets.Values.Where(asset => !asset.inUse).ToList();
            foreach (var asset in assets) {
                allAssets.Remove(asset.name);
                asset.Dispose();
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