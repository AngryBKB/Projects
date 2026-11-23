#if UNITY_EDITOR
using System;
using System.IO;
using UnityEngine;

namespace Framework.Core
{
    internal class AssetDatabaseLoader : AssetLoader
    {
        public override AssetLoaderType loaderType
        {
            get { return AssetLoaderType.AssetDatabase; }
        }
        
        public AssetDatabaseLoader(AssetsMode mode) : base(mode)
        {
        }

        public override bool HasAsset(string path)
        {
            if (Path.HasExtension(path))
            {
                if (File.Exists(path))
                {
                    return true;
                }
                
                return File.Exists(string.Format("{0}{1}", rootPath, path));
            }

            return base.HasAsset(path);
        }

        public override Asset LoadAsset(string path, Type type, bool async)
        {
            var allAsset = allAssets[AssetLoadMode.Asset];
            var assetKey = GetAssetKey(path, type);
            if (!allAsset.TryGetValue(assetKey, out var asset))
            {
                asset = new AssetDatabaseAsset(path, assetKey, type);
                asset.rootPath = rootPath;
                allAsset.Add(assetKey, asset);

                if (async)
                {
                    AddToLoadingAsset(asset);
                }
            }

            asset.Retain();
            asset.Load(async);
            return asset;
        }
        
        public override Asset LoadAssetWithSubAssets(string path, Type type, bool async)
        {
            var allAsset = allAssets[AssetLoadMode.AssetWithSubAssets];
            var assetKey = GetAssetKey(path, type);
            if (!allAsset.TryGetValue(assetKey, out var asset))
            {
                asset = new AssetDatabaseSubAsset(path, assetKey, type);
                asset.rootPath = rootPath;
                allAsset.Add(assetKey, asset);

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
            var allAsset = allAssets[AssetLoadMode.Scene];
            if (!allAsset.TryGetValue(path, out var asset))
            {
                asset = new AssetDatabaseSceneAsset(path);
                asset.rootPath = rootPath;
                asset.Load(true);
                allAsset.Add(path, asset);
                AddToLoadingAsset(asset);
            }
            else if (!asset.isDone)
            {
                asset.Load(true);
                AddToLoadingAsset(asset);
            }
            
            asset.Retain();
            return asset;
        }

        public override AsyncOperation UnloadScene(string path)
        {
            var allAsset = allAssets[AssetLoadMode.Scene];
            if (allAsset.TryGetValue(path, out var asset) && asset is SceneAsset sceneAsset)
            {
                if (sceneAsset.CheckCanUnload() && sceneAsset.Release())
                {
                    return sceneAsset.UnloadAsync();
                }
            }

            return null;
        }

        public override string GetAssetLoadName(string asset)
        {
            return PathUtility.Combine(rootPath, asset);
        }

        public override string GetAssetLoadPath()
        {
            return rootPath;
        }

        public override string GetAssetLoadPath(string asset)
        {
            return PathUtility.Combine(rootPath, asset);
        }
        
        public override AssetsDebuggerData CreateAssetsDebuggerAssetData()
        {
            return new AssetsDebuggerData();
        }

        public override void ToString(System.Text.StringBuilder builder)
        {
            builder.AppendLine("AssetDatabase Loader:");
            foreach (var allAsset in allAssets)
            {
                builder.AppendFormat("all AssetDatabase Assets {0} ({1}):\n", allAsset.Key, allAsset.Value.Count);
                foreach (var asset in allAsset.Value.Values)
                {
                    asset.ToString(builder);
                }
            }
        }
    }
}
#endif