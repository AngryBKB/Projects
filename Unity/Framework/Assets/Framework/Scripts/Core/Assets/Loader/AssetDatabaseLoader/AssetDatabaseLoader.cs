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

        public override Asset LoadAsset(string path, bool async)
        {
            if (!allAssets.TryGetValue(path, out var asset))
            {
                asset = new AssetDatabaseAsset(path);
                asset.rootPath = rootPath;
                allAssets.Add(path, asset);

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
            if (!allAssets.TryGetValue(path, out var asset))
            {
                asset = new AssetDatabaseSceneAsset(path);
                asset.rootPath = rootPath;
                allAssets.Add(path, asset);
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
            builder.AppendLine($"all AssetDatabase Assets({allAssets.Count}):");
            foreach (var asset in allAssets.Values)
            {
                builder.AppendLine($"{asset}");
            }

            return builder.ToString().TrimEnd('\n', '\r');
        }
    }
}
#endif