using System.Linq;
using UnityEngine;
using System.Collections.Generic;

namespace Framework.Core {
    internal class AssetBundleLoader : AssetLoader {
        private readonly Dictionary<string, string[]> allDependencies = new Dictionary<string, string[]>();
        
        private readonly Dictionary<string, AssetBundleRecorder> recorders = new Dictionary<string, AssetBundleRecorder>();
        private readonly Dictionary<string, AssetBundleFile> allFiles = new Dictionary<string, AssetBundleFile>();
        private readonly Dictionary<string, AssetBundleFile> loadingFiles = new Dictionary<string, AssetBundleFile>();

        public override void Init() {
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
            
            AssetBundleFile.Init();
        }

        public override void Update() {
            if (loadingFiles.Count == 0) {
                return;
            }
            
            foreach (var key in loadingFiles.Keys.ToArray()) {
                var file = loadingFiles[key];
                if (!file.Update()) {
                    loadingFiles.Remove(key);
                }
            }
        }

        public override Asset LoadAsset<T>(string path) {
            if (!recorders.TryGetValue(path, out var recorder)) {
                return null;
            }
            
            var file = GetAssetBundleFile(recorder.assetBundleName);
            var asset = file.LoadAsset(recorder.assetName, typeof(T));
            return asset;
        }

        public override void LoadAssetAsync<T>(string path, Callback<Asset> onLoadedAsset) {
            if (onLoadedAsset == null) {
                return;
            }
            
            if (!recorders.TryGetValue(path, out var recorder)) {
                onLoadedAsset.SafeInvoke(null);
                return;
            }
            
            var file = GetAssetBundleFile(recorder.assetBundleName);
            file.LoadAssetAsync(recorder.assetName, typeof(T), onLoadedAsset);
            loadingFiles[file.assetBundleName] = file;
        }

        private AssetBundleFile GetAssetBundleFile(string assetBundleName) {
            if (!RequireAssetBundleFile(assetBundleName, out var file)) {
                return file;
            }
            
            var dependencies = allDependencies[assetBundleName];
            foreach (var dependency in dependencies) {
                RequireAssetBundleFile(dependency, out var temp);
                file.dependencies.Add(temp);
                temp.Retain();
            }

            return file;
        }

        private bool RequireAssetBundleFile(string assetBundleName, out AssetBundleFile file) {
            if (allFiles.TryGetValue(assetBundleName, out file)) {
                return false;
            }
            
            file = new AssetBundleFile(assetBundleName);
            allFiles.Add(assetBundleName, file);
            return true;
        }

        public static string GetAssetBundlePath(string assetBundleName) {
            var path = $"{PathUtility.HotAssetBundlePath}/{assetBundleName}";
            return System.IO.File.Exists(path) ? path : $"{PathUtility.LocalAssetBundlePath}/{assetBundleName}";
        }

        public override void UnloadUnusedAssets()
        {
            var temps = new List<string>();
            foreach (var file in allFiles.Values)
            {
                if (!file.inUse)
                {
                    temps.Add(file.assetBundleName);
                    file.Dispose();
                }
            }

            foreach (var temp in temps)
            {
                allFiles.Remove(temp);
            }
            
            base.UnloadUnusedAssets();
        }

        public override void Dispose() {
            recorders.Clear();
            allFiles.Clear();
            loadingFiles.Clear();
            AssetBundleFile.Clear();
            AssetBundle.UnloadAllAssetBundles(true);
            base.Dispose();
        }

#if UNITY_EDITOR
        public override string ToString() {
            var builder = new System.Text.StringBuilder();
            builder.AppendLine($"[AssetBundle Loader]----------------------------------------");
            builder.AppendLine($"all AssetBundle Files({allFiles.Count}):");
            foreach (var file in allFiles.Values) {
                builder.AppendLine($"{file}");
            }

            builder.AppendLine($"\nloading AssetBundle Files({loadingFiles.Count}):");
            foreach (var file in loadingFiles.Values) {
                builder.AppendLine($"{file}");
            }

            return builder.ToString().TrimEnd('\n', '\r');
        }
#endif
    }
}