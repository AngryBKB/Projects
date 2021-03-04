using System.Linq;
using UnityEngine;
using System.Collections.Generic;

namespace Framework.Core
{
    internal class AssetBundleLoader : AssetLoader
    {
        private readonly Dictionary<string, AssetBundleFile> allFiles = new Dictionary<string, AssetBundleFile>();

        private readonly Dictionary<string, AssetBundleRecorder> recorders =
            new Dictionary<string, AssetBundleRecorder>();

        public override void Init()
        {
            base.Init();

            var configBytes = IOUtility.ReadAllBytes(PathUtility.AssetBundleRecorderFilePath);
            var buffer = new BinaryBuffer(configBytes);
            buffer.Decrypt(PathUtility.RecorderKey);

            var count = buffer.ReadInt();
            for (var i = 0; i < count; i++)
            {
                var recorder = new AssetBundleRecorder
                {
                    path = buffer.ReadString(),
                    assetName = buffer.ReadString(),
                    assetBundleNames = buffer.ReadStringArray()
                };

                recorders.Add(recorder.path, recorder);
            }
        }

        public override void Update()
        {
            if (loadingAssets.Count == 0)
            {
                return;
            }

            var assets = loadingAssets.Values.Where(asset => !asset.Update()).ToList();
            foreach (var asset in assets)
            {
                loadingAssets.Remove(asset.name);
            }
        }

        public override Asset LoadAsset(string path, bool async)
        {
            var asset = base.LoadAsset(path, async);
            if (asset != null)
            {
                return asset;
            }

            if (!recorders.TryGetValue(path, out var recorder))
            {
                return Asset.Empty(path);
            }

            var assetName = recorder.assetName;
            if (!allAssets.TryGetValue(assetName, out asset))
            {
                var files = GetAssetBundleFiles(recorder.assetBundleNames);
                asset = new AssetBundleAsset(assetName, files);
                allAssets.Add(assetName, asset);

                if (async)
                {
                    loadingAssets[assetName] = asset;
                }
            }

            asset.Retain();
            asset.Load(async);
            return asset;
        }

        public override Asset LoadScene(string path)
        {
            if (!recorders.TryGetValue(path, out var recorder))
            {
                return Asset.Empty(path);
            }

            var assetName = recorder.assetName;
            if (!allAssets.TryGetValue(assetName, out var asset))
            {
                var files = GetAssetBundleFiles(recorder.assetBundleNames);
                asset = new SceneAsset(assetName, files);
                asset.Load(true);
                allAssets.Add(assetName, asset);
                loadingAssets[assetName] = asset;
            }

            asset.Retain();
            return asset;
        }

        private AssetBundleFile[] GetAssetBundleFiles(string[] assetbundleNames)
        {
            var files = new AssetBundleFile[assetbundleNames.Length];
            for (int i = 0; i < assetbundleNames.Length; i++)
            {
                files[i] = RequireAssetBundleFile(assetbundleNames[i]);
            }

            return files;
        }

        private AssetBundleFile RequireAssetBundleFile(string assetBundleName)
        {
            if (!allFiles.TryGetValue(assetBundleName, out var file))
            {
                file = new AssetBundleFile(assetBundleName);
                allFiles.Add(assetBundleName, file);
            }

            file.Retain();
            return file;
        }

        public static string GetAssetBundlePath(string assetBundleName)
        {
            var path = $"{PathUtility.HotAssetBundlePath}/{assetBundleName}";
            return System.IO.File.Exists(path) ? path : $"{PathUtility.LocalAssetBundlePath}/{assetBundleName}";
        }

        public override AsyncOperation UnloadUnusedAssets()
        {
            var assets = allAssets.Values.Where(asset => !asset.inUse).ToList();
            foreach (var asset in assets)
            {
                allAssets.Remove(asset.name);
                asset.Dispose();
            }

            var files = allFiles.Values.Where(file => !file.inUse).ToList();
            foreach (var file in files)
            {
                allFiles.Remove(file.assetBundleName);
                file.Dispose();
            }

            return base.UnloadUnusedAssets();
        }

        public override void Dispose()
        {
            base.Dispose();

            foreach (var file in allFiles.Values)
            {
                file.Dispose();
            }

            allFiles.Clear();
            recorders.Clear();
            AssetBundle.UnloadAllAssetBundles(true);
        }

#if UNITY_EDITOR
        public override string ToString()
        {
            var builder = new System.Text.StringBuilder();
            builder.AppendLine($"[AssetBundle Loader]----------------------------------------");
            builder.AppendLine($"all Assets ({allAssets.Count}):");
            foreach (var asset in allAssets.Values)
            {
                builder.AppendLine($"{asset}");
            }

            builder.AppendLine($"\nall AssetBundle Files({allFiles.Count}):");
            foreach (var file in allFiles.Values)
            {
                builder.AppendLine($"{file}");
            }

            return builder.ToString().TrimEnd('\n', '\r');
        }
#endif
    }
}