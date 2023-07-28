using System.Linq;
using UnityEngine;
using System.Collections.Generic;

namespace Framework.Core
{
    internal class AssetBundleLoader : AssetLoader
    {
        private readonly Dictionary<string, AssetBundleFile> allFiles = new Dictionary<string, AssetBundleFile>(64);
#if UNITY_EDITOR
        public override AssetLoaderType loaderType
        {
            get { return AssetLoaderType.AssetBundle; }
        }
#endif
        
        public override Asset LoadAsset(string path, bool async)
        {
            if (!assetsManifest.TryGetValue(path, out var assetManifest))
            {
                var empty = Asset.Empty(path);
#if UNITY_EDITOR
                empty.rootPath = rootPath;
#endif
                return empty;
            }

            var assetName = assetManifest.assetName;
            if (!allAssets.TryGetValue(assetName, out var asset))
            {
                var files = GetAssetBundleFiles(assetManifest.assetBundleNames);
                asset = new AssetBundleAsset(assetName, files);
#if UNITY_EDITOR
                asset.rootPath = rootPath;
#endif
                allAssets.Add(assetName, asset);

                if (async)
                {
                    AddToLoadingAsset(asset);
                }
            }

            asset.Retain();
            asset.Load(async);
            return asset;
        }

        public override Asset LoadScene(string path)
        {
            if (!assetsManifest.TryGetValue(path, out var assetManifest))
            {
                var empty = Asset.Empty(path);
#if UNITY_EDITOR
                empty.rootPath = rootPath;
#endif
                return empty;
            }

            var assetName = assetManifest.assetName;
            if (!allAssets.TryGetValue(assetName, out var asset))
            {
                var files = GetAssetBundleFiles(assetManifest.assetBundleNames);
                asset = new AssetBundleSceneAsset(assetName, files);
#if UNITY_EDITOR
                asset.rootPath = rootPath;
#endif
                allAssets.Add(assetName, asset);
                AddToLoadingAsset(asset);
                asset.Load(true);
            }
            else if (!asset.isDone)
            {
                AddToLoadingAsset(asset);
            }

            asset.Retain();
            return asset;
        }

        private AssetBundleFile[] GetAssetBundleFiles(string[] assetBundleNames)
        {
            var length = assetBundleNames.Length;
            var files = new AssetBundleFile[length];
            for (var i = 0; i < length; i++)
            {
                files[i] = RequireAssetBundleFile(assetBundleNames[i]);
            }

            return files;
        }

        private AssetBundleFile RequireAssetBundleFile(string assetBundleName)
        {
            if (!allFiles.TryGetValue(assetBundleName, out var file))
            {
                file = new AssetBundleFile(assetBundleName, GetAssetBundleLoadPath(assetBundleName));
                allFiles.Add(assetBundleName, file);
            }

            file.Retain();
            return file;
        }

        public override string GetAssetLoadName(string asset)
        {
            if (assetsManifest.TryGetValue(asset, out var assetManifest))
            {
                return assetManifest.assetName;
            }

            return "";
        }

        public override string GetAssetLoadPath()
        {
            return assetsManifest.GetLoadPath();
        }

        public override string GetAssetLoadPath(string asset)
        {
            if (assetsManifest.TryGetValue(asset, out var assetManifest))
            {
                return GetAssetBundleLoadPath(assetManifest.assetBundleNames[0]);
            }

            return "";
        }

        private string GetAssetBundleLoadPath(string assetBundleName)
        {
            var path = $"{assetsManifest.GetDownloadPath()}/{assetBundleName}";
            return System.IO.File.Exists(path) ? path : $"{assetsManifest.GetLoadPath()}/{assetBundleName}";
        }

        public override AsyncOperation UnloadUnusedAssets()
        {
            var assets = allAssets.Values.Where(asset => !asset.inUse).ToArray();
            foreach (var asset in assets)
            {
                allAssets.Remove(asset.name);
                asset.Dispose();
            }

            var files = allFiles.Values.Where(file => !file.inUse).ToArray();
            foreach (var file in files)
            {
                allFiles.Remove(file.assetBundleName);
                file.Dispose();
            }

            var operation = Resources.UnloadUnusedAssets();
            //GC.Collect();
            return operation;
        }

        public override void Dispose()
        {
            allFiles.Clear();
            assetsManifest.Dispose();
            AssetBundle.UnloadAllAssetBundles(true);
            base.Dispose();
        }

#if UNITY_EDITOR
        public override string ToString()
        {
            var builder = new System.Text.StringBuilder();
            builder.AppendLine("AssetBundle Loader:");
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