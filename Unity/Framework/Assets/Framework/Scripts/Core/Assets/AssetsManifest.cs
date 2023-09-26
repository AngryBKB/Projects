using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core
{
    public class AssetsManifest : IBinaryBufferSerializer, IBinaryBufferDeserializer
    {
        public const string AssetsManifestName = nameof(AssetsManifest);
        public static readonly string runtimeLoadFile = $"{Application.streamingAssetsPath}/{PlatformService.platform}/{AssetsManifestName}";
        public static readonly string runtimeDownloadFile = $"{Application.persistentDataPath}/{PlatformService.platform} Updates/{AssetsManifestName}";
        
        private string version;
        private string downloadUrl;
        private string loadPath;
        private string downloadPath;

        private string assetsManifestHash;
        private Dictionary<string, AssetManifest> assetManifests;
        private List<BundleManifest> bundleManifests;
        private HashSet<int> updateBundles;
        private string assetsCatalogHash;
        private AssetsCatalog assetsCatalog;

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
        
        public int FindBundleIDs(string bundleName)
        {
            for (var i = 0; i < bundleManifests.Count; i++)
            {
                var bundleManifest = bundleManifests[i];
                if (bundleManifest.bundleName == bundleName)
                {
                    return i;
                }
            }

            return -1;
        }
#endif

        public string GetVersion()
        {
            if (!string.IsNullOrEmpty(assetsCatalog.version))
            {
                return assetsCatalog.version;
            }
            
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
        
        public string GetAssetsManifestHash()
        {
            return assetsManifestHash;
        }

        public string GetAssetsCatalogHash()
        {
            return assetsCatalogHash;
        }

        public AssetsCatalog GetAssetsCatalog()
        {
            return assetsCatalog;
        }
        
        internal void UpdateAssetsCatalog(BinaryBuffer buffer)
        {
            assetsCatalogHash = HashUtility.CRC32Value(buffer.GetBuffer(), 0, buffer.GetCount());
            assetsCatalog.OnDeserialize(buffer);

            var catalogs = assetsCatalog.catalogs;
            var count = catalogs.Length;
            if (count > 0)
            {
                if (updateBundles == null)
                {
                    updateBundles = new HashSet<int>(count);
                }
                else
                {
                    updateBundles.Clear();
                }

                for (var i = 0; i < count; i++)
                {
                    updateBundles.Add(catalogs[i].id);
                }
            }
            else
            {
                updateBundles?.Clear();
            }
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
            assetsManifestHash = HashUtility.CRC32Value(buffer.GetBuffer(), 0, buffer.GetCount());
            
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

            assetsCatalogHash = null;
            assetsCatalog.Dispose();
            updateBundles?.Clear();
        }
        
        private string GetBundleLoadPath(int id, string bundleName)
        {
            if (updateBundles != null && updateBundles.Contains(id))
            {
                return IOUtility.Combine(GetDownloadPath(), bundleName);
            }

            return IOUtility.Combine(GetLoadPath(), bundleName);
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
                bundleManifest.loadPath = GetBundleLoadPath(id, bundleManifest.bundleName);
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
                    bundleManifest.loadPath = GetBundleLoadPath(id, bundleManifest.bundleName);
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