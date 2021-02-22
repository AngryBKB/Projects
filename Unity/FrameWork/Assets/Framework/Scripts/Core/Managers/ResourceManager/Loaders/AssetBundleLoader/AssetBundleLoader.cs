using System.Linq;
using UnityEngine;
using System.Collections.Generic;

namespace Framework.Core {
    internal class AssetBundleLoader : AssetLoader {
        private readonly Dictionary<string, string[]> allDependencies = new Dictionary<string, string[]>();
        private readonly Dictionary<string, AssetBundleAsset> allAssets = new Dictionary<string, AssetBundleAsset>();
        private readonly Dictionary<string, AssetBundleAsset> loadingAssets = new Dictionary<string, AssetBundleAsset>();
        private readonly Dictionary<string, AssetBundleFile> allFiles = new Dictionary<string, AssetBundleFile>();
        private readonly Dictionary<string, AssetBundleRecorder> recorders = new Dictionary<string, AssetBundleRecorder>();

        public override void Init() {
            base.Init();
            
            var configBytes = IOUtility.ReadAllBytes(PathUtility.AssetBundleRecorderFilePath);
            var buffer = new BinaryBuffer(configBytes);

            var count = buffer.ReadInt();
            for (var i = 0; i < count; i++) {
                var recorder = new AssetBundleRecorder {
                    path = buffer.ReadString(),
                    assetName = buffer.ReadString(),
                    assetBundleName = buffer.ReadString()
                };
            
                recorders.Add(recorder.path, recorder);
            }

            count = buffer.ReadInt();
            for (var i = 0; i < count; i++) {
                allDependencies.Add(buffer.ReadString(), buffer.ReadStringArray());
            }
        }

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

        public override Asset LoadAsset<T>(string path) {
            return Load(path);
        }

        public override Asset LoadAssetAsync<T>(string path) {
            var asset = Load(path, true);
            loadingAssets.Add(asset.name, asset);
            return asset;
        }

        private AssetBundleAsset Load(string path, bool async = false) {
            if (!recorders.TryGetValue(path, out var recorder)) {
                return AssetBundleAsset.Default();
            }

            var assetName = recorder.assetName;
            if (!allAssets.TryGetValue(assetName, out var asset)) {
                var (file, files) = GetAssetBundleFile(recorder.assetBundleName);
                asset = new AssetBundleAsset(assetName, file, files);
                allAssets.Add(assetName, asset);
            }
            
            asset.Retain();
            asset.Load(async);
            return asset;
        }

        private (AssetBundleFile, List<AssetBundleFile>) GetAssetBundleFile(string assetBundleName) {
            var file = RequireAssetBundleFile(assetBundleName);

            var dependencies = allDependencies[assetBundleName];
            var files = dependencies.Select(RequireAssetBundleFile).ToList();

            return (file, files);
        }

        private AssetBundleFile RequireAssetBundleFile(string assetBundleName) {
            if (allFiles.TryGetValue(assetBundleName, out var file)) {
                return file;
            }
            
            file = new AssetBundleFile(assetBundleName);
            allFiles.Add(assetBundleName, file);
            return file;
        }

        public static string GetAssetBundlePath(string assetBundleName) {
            var path = $"{PathUtility.HotAssetBundlePath}/{assetBundleName}";
            return System.IO.File.Exists(path) ? path : $"{PathUtility.LocalAssetBundlePath}/{assetBundleName}";
        }

        public override AsyncOperation UnloadUnusedAssets() {
            var temps = new List<string>();
            foreach (var file in allFiles.Values) {
                if (!file.inUse) {
                    temps.Add(file.assetBundleName);
                    file.Dispose();
                }
            }

            foreach (var temp in temps) {
                allFiles.Remove(temp);
            }
            
            return base.UnloadUnusedAssets();
        }

        public override void Dispose() {
            recorders.Clear();
            allFiles.Clear();
            loadingAssets.Clear();
            AssetBundle.UnloadAllAssetBundles(true);
            base.Dispose();
        }

#if UNITY_EDITOR
        public override string ToString() {
            var builder = new System.Text.StringBuilder();
            builder.AppendLine($"[AssetBundle Loader]----------------------------------------");
            builder.AppendLine($"\nall Assets ({allAssets.Count}):");
            foreach (var asset in allAssets.Values) {
                builder.AppendLine($"{asset}");
            }
            
            builder.AppendLine($"all AssetBundle Files({allFiles.Count}):");
            foreach (var file in allFiles.Values) {
                builder.AppendLine($"{file}");
            }
            
            builder.AppendLine($"all AssetBundle Files({allFiles.Count}):");
            foreach (var file in allFiles.Values) {
                builder.AppendLine($"{file}");
            }

            return builder.ToString().TrimEnd('\n', '\r');
        }
#endif
    }
}