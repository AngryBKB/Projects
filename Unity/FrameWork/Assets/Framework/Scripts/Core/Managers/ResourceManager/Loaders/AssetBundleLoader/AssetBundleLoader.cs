using System.Linq;
using UnityEngine;
using System.Collections.Generic;

namespace Framework.Core {
    internal class AssetBundleLoader : AssetLoader {
        private readonly Dictionary<string, string[]> allDependencies = new Dictionary<string, string[]>();
        private readonly Dictionary<string, AssetBundleFile> allFiles = new Dictionary<string, AssetBundleFile>();
        private readonly Dictionary<string, AssetBundleAsset> allAssets = new Dictionary<string, AssetBundleAsset>();
        private readonly Dictionary<string, AssetBundleAsset> loadingAssets = new Dictionary<string, AssetBundleAsset>();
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

        private AssetBundleAsset Load(string path, bool async = false) {
            if (!recorders.TryGetValue(path, out var recorder)) {
                return AssetBundleAsset.Default();
            }

            var assetName = recorder.assetName;
            if (!allAssets.TryGetValue(assetName, out var asset)) {
                var files = GetAssetBundleFiles(recorder.assetBundleName);
                asset = new AssetBundleAsset(assetName, files);
                allAssets.Add(assetName, asset);
            }
            
            asset.Retain();
            asset.Load(async);
            return asset;
        }

        private List<AssetBundleFile> GetAssetBundleFiles(string assetBundleName) {
            var files = new List<AssetBundleFile> {RequireAssetBundleFile(assetBundleName)};

            var dependencies = allDependencies[assetBundleName];
            files.AddRange(dependencies.Select(RequireAssetBundleFile));

            return files;
        }

        private AssetBundleFile RequireAssetBundleFile(string assetBundleName) {
            if (!allFiles.TryGetValue(assetBundleName, out var file)) {
                file = new AssetBundleFile(assetBundleName);
                allFiles.Add(assetBundleName, file);
            }
            
            file.Retain();
            return file;
        }

        public static string GetAssetBundlePath(string assetBundleName) {
            var path = $"{PathUtility.HotAssetBundlePath}/{assetBundleName}";
            return System.IO.File.Exists(path) ? path : $"{PathUtility.LocalAssetBundlePath}/{assetBundleName}";
        }

        public override AsyncOperation UnloadUnusedAssets() {
            var temps = new List<string>();

            foreach (var asset in allAssets.Values) {
                if (!asset.inUse) {
                    temps.Add(asset.name);
                    asset.Dispose();
                }
            }

            foreach (var temp in temps) {
                allAssets.Remove(temp);
            }
            
            temps.Clear();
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
            allFiles.Clear();
            recorders.Clear();
            allAssets.Clear();
            loadingAssets.Clear();
            allDependencies.Clear();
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
            
            builder.AppendLine($"\nall AssetBundle Files({allFiles.Count}):");
            foreach (var file in allFiles.Values) {
                builder.AppendLine($"{file}");
            }

            return builder.ToString().TrimEnd('\n', '\r');
        }
#endif
    }
}