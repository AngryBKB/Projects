using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core
{
    public class AssetsManifest : IBinaryBufferSerializer, IBinaryBufferDeserializer
    {
        public const string AssetsManifestName = nameof(AssetsManifest);
        public static readonly string runtimeLoadFile = $"{Application.streamingAssetsPath}/{PlatformService.platform}/{AssetsManifestName}";
        public static readonly string runtimeDownloadFile = $"{Application.persistentDataPath}/{PlatformService.platform}/{AssetsManifestName}";

        private string version;
        private string downloadUrl;
        private string loadPath;
        private string downloadPath;
        private Dictionary<string, AssetManifest> assets;// = new Dictionary<string, AssetManifest>(64);

#if UNITY_EDITOR
        public Dictionary<string, AssetManifest> Assets
        {
            get
            {
                return assets;
            }
            set
            {
                assets = value;
            }
        }

        public void AddAssetManifest(AssetManifest assetManifest)
        {
            assets.Add(assetManifest.path, assetManifest);
        }

        public void SetVersion(string inVersion)
        {
            version = inVersion;
        }

        public void SetDownloadUrl(string url)
        {
            downloadUrl = url;
        }

        public void SetLoadPath(string path)
        {
            loadPath = path;
        }

        public void SetDownloadPath(string path)
        {
            downloadPath = path;
        }
#endif

        public string GetVersion()
        {
            return version;
        }

        public string GetDownloadUrl()
        {
            return downloadUrl;
        }

        public string GetLoadPath()
        {
            return loadPath;
        }

        public string GetDownloadPath()
        {
            return downloadPath;
        }
        
        public void OnSerialize(BinaryBuffer buffer)
        {
            buffer.Write(version);
            buffer.Write(downloadUrl);
            buffer.Write(loadPath);
            buffer.Write(downloadPath);

            buffer.Write(assets.Count);
            foreach (var asset in assets.Values)
            {
                buffer.Write(asset.path);
                buffer.Write(asset.assetName);
                buffer.Write(asset.assetBundleNames);
            }
        }

        public void OnDeserialize(BinaryBuffer buffer)
        {
            buffer.Read(out version);
            buffer.Read(out downloadUrl);
            buffer.Read(out loadPath);
            buffer.Read(out downloadPath);

            downloadUrl = StringEvaluator.Evaluate(downloadUrl);
            loadPath = StringEvaluator.Evaluate(loadPath);
            downloadPath = StringEvaluator.Evaluate(downloadPath);
            
            buffer.Read(out int count);
            if (assets == null)
            {
                assets = new Dictionary<string, AssetManifest>(count);
            }
            else
            {
                assets.Clear();
            }
            
            for (var i = 0; i < count; i++)
            {
                buffer.Read(out string path);
                buffer.Read(out string assetName);
                buffer.Read(out string[] assetBundleNames);
                assets.Add(path, new AssetManifest(path, assetName, assetBundleNames));
            }
        }

        public bool TryGetValue(string path, out AssetManifest assetManifest)
        {
            return assets.TryGetValue(path, out assetManifest);
        }

        public void Dispose()
        {
            assets = null;
            version = null;
            downloadUrl = null;
            loadPath = null;
            downloadPath = null;
        }
    }

    public struct AssetManifest
    {
        public readonly string path;
        public readonly string assetName;
        public readonly string[] assetBundleNames;

        public AssetManifest(string path, string assetName, string[] assetBundleNames)
        {
            this.path = path;
            this.assetName = assetName;
            this.assetBundleNames = assetBundleNames;
        }
    }
}