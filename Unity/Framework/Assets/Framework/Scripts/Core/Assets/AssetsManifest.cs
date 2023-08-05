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

        private Dictionary<string, AssetManifest> assetManifests;
        private List<BundleManifest> bundleManifests;

#if UNITY_EDITOR
        
        public void SetAssetManifests(Dictionary<string, AssetManifest> manifests)
        {
            assetManifests = manifests;
        }

        public Dictionary<string, AssetManifest> GetAssetManifests()
        {
            return assetManifests;
        }

        public void SetBundleManifests(List<BundleManifest> manifests)
        {
            bundleManifests = manifests;
        }
        
        public List<BundleManifest> GetBundleManifests()
        {
            return bundleManifests;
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

            buffer.Write(assetManifests.Count);
            foreach (var manifest in assetManifests.Values)
            {
                buffer.Write(manifest.loadName);
                buffer.Write(manifest.assetName);
                buffer.Write(manifest.bundleIDs);
            }

            buffer.Write(bundleManifests.Count);
            foreach (var manifest in bundleManifests)
            {
                buffer.Write(manifest.bundleName);
                buffer.Write(manifest.fileSize);
                buffer.Write((byte)manifest.encryptionMethod);
                buffer.Write(manifest.encryptionKey);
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
            if (assetManifests == null)
            {
                assetManifests = new Dictionary<string, AssetManifest>(count);
            }
            else
            {
                assetManifests.Clear();
            }
            
            for (var i = 0; i < count; i++)
            {
                buffer.Read(out string loadName);
                buffer.Read(out string assetName);
                buffer.Read(out int[] bundleIDs);
                assetManifests.Add(loadName, new AssetManifest(loadName, assetName, bundleIDs));
            }

            buffer.Read(out count);
            if (bundleManifests == null)
            {
                bundleManifests = new List<BundleManifest>(count);
            }
            else
            {
                bundleManifests.Clear();
            }

            for (var i = 0; i < count; i++)
            {
                buffer.Read(out string bundleName);
                buffer.Read(out int fileSize);
                buffer.Read(out byte method);
                buffer.Read(out byte key);
                bundleManifests.Add(new BundleManifest(bundleName, fileSize, (BundleEncryptionMethod)method, key));
            }
        }

        public bool TryGetValue(string loadName, out AssetManifest assetManifest)
        {
            return assetManifests.TryGetValue(loadName, out assetManifest);
        }

        public bool TryGetValue(int id, out BundleManifest bundleManifest)
        {
            if (id >= 0 && id < bundleManifests.Count)
            {
                bundleManifest = bundleManifests[id];
                return true;
            }

            bundleManifest = default;
            return false;
        }
        
        public bool TryGetValue(string loadName, out BundleManifest bundleManifest)
        {
            if (assetManifests.TryGetValue(loadName, out var assetManifest) && assetManifest.bundleIDs.Length > 0)
            {
                var id = assetManifest.bundleIDs[0];
                if (id >= 0 && id < bundleManifests.Count)
                {
                    bundleManifest = bundleManifests[id];
                    return true;
                }
            }

            bundleManifest = default;
            return false;
        }

        public void Dispose()
        {
            assetManifests = null;
            version = null;
            downloadUrl = null;
            loadPath = null;
            downloadPath = null;
        }
    }

    public struct AssetManifest
    {
        public readonly string loadName;
        public readonly string assetName;
        public readonly int[] bundleIDs;

        public AssetManifest(string loadName, string assetName, int[] bundleIDs)
        {
            this.loadName = loadName;
            this.assetName = assetName;
            this.bundleIDs = bundleIDs;
        }
    }

    public struct BundleManifest
    {
        public readonly string bundleName;
        public readonly int fileSize;
        public readonly BundleEncryptionMethod encryptionMethod;
        public readonly byte encryptionKey;
        
        public string loadPath;

        public BundleManifest(string bundleName, int fileSize, BundleEncryptionMethod encryptionMethod, byte encryptionKey)
        {
            this.bundleName = bundleName;
            this.fileSize = fileSize;
            this.encryptionMethod = encryptionMethod;
            this.encryptionKey = encryptionKey;
            loadPath = null;
        }
    }
}