using System;

#if UNITY_EDITOR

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

        public override Asset LoadAsset(string path, Type type, bool async)
        {
            var allAsset = allAssets[AssetMode_Asset];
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
            var allAsset = allAssets[AssetMode_AssetWithSubAssets];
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
            var allAsset = allAssets[AssetMode_Asset];
            if (!allAsset.TryGetValue(path, out var asset))
            {
                asset = new AssetDatabaseSceneAsset(path);
                asset.rootPath = rootPath;
                allAsset.Add(path, asset);
                AddToLoadingAsset(asset);
                asset.Load(true);
            }

            asset.Retain();
            return asset;
        }

        public override string GetAssetLoadName(string asset)
        {
            return $"{rootPath}/{asset}";
        }

        public override string GetAssetLoadPath()
        {
            return rootPath;
        }

        public override string GetAssetLoadPath(string asset)
        {
            return $"{rootPath}/{asset}";
        }
        
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public override AssetsDebuggerData CreateAssetsDebuggerAssetData()
        {
            return new AssetsDebuggerData();
        }
#endif

        public override string ToString()
        {
            var builder = new System.Text.StringBuilder();
            builder.AppendLine("AssetDatabase Loader:");

            foreach (var allAsset in allAssets)
            {
                builder.AppendLine($"all AssetDatabase Assets {allAsset.Key} ({allAsset.Value.Count}):");
                foreach (var asset in allAsset.Value.Values)
                {
                    builder.AppendLine($"{asset}");
                }
            }
  

            return builder.ToString().TrimEnd('\n', '\r');
        }
    }
}
#endif