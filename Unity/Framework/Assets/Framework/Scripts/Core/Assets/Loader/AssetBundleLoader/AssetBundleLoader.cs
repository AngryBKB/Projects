using System.Linq;
using UnityEngine;
using System.Collections.Generic;

namespace Framework.Core
{
    internal class AssetBundleLoader : AssetLoader
    {
        private readonly Dictionary<int, AssetBundleFile> allFiles = new Dictionary<int, AssetBundleFile>(64);
#if UNITY_EDITOR
        public override AssetLoaderType loaderType
        {
            get { return AssetLoaderType.AssetBundle; }
        }
#endif
        
        public override Asset LoadAsset(string path, bool async)
        {
            if (!assetsManifest.TryGetValue(path, out AssetManifest assetManifest))
            {
                return CreateEmptyAsset(path);
            }

            var assetName = assetManifest.assetName;
            if (!allAssets.TryGetValue(assetName, out var asset))
            {
                if (!TryGetAssetBundleFiles(assetManifest, out var files))
                {
                    return CreateEmptyAsset(path);
                }
                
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
            if (!assetsManifest.TryGetValue(path, out AssetManifest assetManifest))
            {
                return CreateEmptyAsset(path);
            }

            var assetName = assetManifest.assetName;
            if (!allAssets.TryGetValue(assetName, out var asset))
            {
                if (!TryGetAssetBundleFiles(assetManifest, out var files))
                {
                    return CreateEmptyAsset(path);
                }
                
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

        private bool TryGetAssetBundleFiles(AssetManifest manifest, out AssetBundleFile[] files)
        {
            var length = manifest.bundleIDs.Length;
            files = new AssetBundleFile[length];
            for (var i = 0; i < length; i++)
            {
                if (!RequireAssetBundleFile(manifest.bundleIDs[i], out files[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private bool RequireAssetBundleFile(int bundleID, out AssetBundleFile file)
        {
            if (!allFiles.TryGetValue(bundleID, out file))
            {
                if (assetsManifest.TryGetValue(bundleID, out var bundleManifest))
                {
                    bundleManifest.loadPath = GetAssetBundleLoadPath(bundleManifest.bundleName);
                    file = new AssetBundleFile(bundleManifest);
                    allFiles.Add(bundleID, file);
                    return true;
                }

                return false;
            }

            return true;
        }

        private Asset CreateEmptyAsset(string path)
        {
            var empty = Asset.Empty(path);
#if UNITY_EDITOR
            empty.rootPath = rootPath;
#endif
            return empty;
        }

        public override string GetAssetLoadName(string asset)
        {
            if (assetsManifest.TryGetValue(asset, out AssetManifest assetManifest))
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
            if (assetsManifest.TryGetValue(asset, out BundleManifest bundleManifest))
            {
                return GetAssetBundleLoadPath(bundleManifest.bundleName);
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

            var ids = allFiles.Where(file => !file.Value.inUse).Select(file => file.Key).ToArray();
            foreach (var id in ids)
            {
                var file = allFiles[id];
                allFiles.Remove(id);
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
        
        
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public override AssetsDebuggerData CreateAssetsDebuggerAssetData()
        {
            var data = new AssetsDebuggerData
            {
                frame = Time.frameCount
            };

            foreach (var asset in allAssets.Values)
            {
                var assetData = asset.CreateAssetsDebuggerAssetData();
                data.assetDatas.Add(assetData);
            }

            foreach (var file in allFiles.Values)
            {
                var fileData = file.CreateAssetsDebuggerFileData();
                data.fileDatas.Add(fileData);
            }

            return data;
        }
#endif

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