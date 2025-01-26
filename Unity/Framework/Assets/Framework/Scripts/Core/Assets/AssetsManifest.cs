using System;
using System.Collections.Generic;
using UnityEngine;
using Framework.Cryptography;
using Framework.Hash;

namespace Framework.Core
{
    public class AssetsManifest : IBinaryBufferSerializer, IBinaryBufferDeserializer
    {
        public const string AssetsManifestName = nameof(AssetsManifest);
        public static readonly string runtimeLoadFile = StringUtility.Format("{0}/{1}/{2}", Application.streamingAssetsPath, PlatformService.platform, AssetsManifestName);
        public static readonly string runtimeDownloadFile = StringUtility.Format("{0}/{1} Updates/{2}", Application.persistentDataPath, PlatformService.platform, AssetsManifestName);
        
        private string version;
        private string downloadUrl;
        private string loadPath;
        private string downloadPath;
        private string downloadTempPath;

        private string assetsManifestHash;
        private Dictionary<string, AssetManifest> assetManifests;
        private List<BundleManifest> bundleManifests;
        private HashSet<int> updateBundles;
        private string assetsCatalogHash;
        private AssetsCatalog assetsCatalog;

        private Dictionary<string, string> loadNameMap;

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

        public void SetDownloadTempPath(string path)
        {
            downloadTempPath = path;
        }
#endif

        public string GetVersion()
        {
            if (!string.IsNullOrEmpty(assetsCatalogHash))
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

        public string GetDownloadTempPath()
        {
            return downloadTempPath;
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

        internal void UpdateAssetsCatalog(BinaryBuffer buffer, string hash = null)
        {
            if (hash == null)
            {
                hash = Crc32Utility.Value(buffer.GetBuffer(), 0, buffer.GetCount());
            }

            assetsCatalogHash = hash;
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

#if UNITY_EDITOR
        public bool AddLoadName(string loadName, string srcLoadName, out string errorLoadName)
        {
            if (loadNameMap == null)
            {
                loadNameMap = new Dictionary<string, string>();
            }

            if (loadNameMap.TryGetValue(loadName, out errorLoadName))
            {
                return false;
            }

            loadNameMap[loadName] = srcLoadName;
            return true;
        }
#endif
        
        public void OnSerialize(BinaryBuffer buffer)
        {
            buffer.Write(version);
            buffer.Write(downloadUrl);
            buffer.Write(loadPath);
            buffer.Write(downloadPath);
            buffer.Write(downloadTempPath);

            var count = assetManifests == null ? 0 : assetManifests.Count;
            buffer.Write(count);
            if (count > 0)
            {
                foreach (var manifest in assetManifests.Values)
                {
                    buffer.Write(manifest.loadName);
                    buffer.Write(manifest.assetName);
                    buffer.Write(manifest.bundleIDs);
                }
            }
            
            count = bundleManifests == null ? 0 : bundleManifests.Count;
            buffer.Write(count);
            if (count > 0)
            {
                foreach (var manifest in bundleManifests)
                {
                    buffer.Write(manifest.bundleName);
                    buffer.Write(manifest.crc);
                    buffer.Write(manifest.size);
                    buffer.Write((byte)manifest.encryptionMethod);
                    buffer.Write(manifest.encryptionKey);
                }
            }

            count = loadNameMap == null ? 0 : loadNameMap.Count;
            buffer.Write(count);
            if (count > 0)
            {
                foreach (var map in loadNameMap)
                {
                    buffer.Write(map.Key);
                    buffer.Write(map.Value);
                }
            }
        }

        public void OnDeserialize(BinaryBuffer buffer)
        {
            assetsManifestHash = Crc32Utility.Value(buffer.GetBuffer(), 0, buffer.GetCount());
            
            buffer.Read(out version);
            buffer.Read(out downloadUrl);
            buffer.Read(out loadPath);
            buffer.Read(out downloadPath);
            buffer.Read(out downloadTempPath);

            downloadUrl = StringEvaluator.Evaluate(downloadUrl);
            loadPath = StringEvaluator.Evaluate(loadPath);
            downloadPath = StringEvaluator.Evaluate(downloadPath);
            downloadTempPath = StringEvaluator.Evaluate(downloadTempPath);
            
            buffer.Read(out int count);
            if (assetManifests == null)
            {
                if (count > 0)
                {
                    assetManifests = new Dictionary<string, AssetManifest>(count);
                }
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
                if (count > 0)
                {
                    bundleManifests = new List<BundleManifest>(count);
                }
            }
            else
            {
                bundleManifests.Clear();
            }

            for (var i = 0; i < count; i++)
            {
                buffer.Read(out string bundleName);
                buffer.Read(out string crc);
                buffer.Read(out int size);
                buffer.Read(out byte method);
                buffer.Read(out byte key);
                bundleManifests.Add(new BundleManifest(bundleName, crc, size, (BundleEncryptionMethod)method, key));
            }

            buffer.Read(out count);
            if (loadNameMap == null)
            {
                if (count > 0)
                {
                    loadNameMap = new Dictionary<string, string>(count);
                }
            }
            else
            {
                loadNameMap.Clear();
            }

            for (var i = 0; i < count; i++)
            {
                buffer.Read(out string key);
                buffer.Read(out string value);
                loadNameMap.Add(key, value);
            }

            assetsCatalogHash = null;
            assetsCatalog.Dispose();
            updateBundles?.Clear();
        }

        private string GetBundleLoadPath(int id, string bundleName)
        {
            if (updateBundles != null && updateBundles.Contains(id))
            {
                return PathUtility.Combine(downloadPath, bundleName);
            }

            return PathUtility.Combine(loadPath, bundleName);
        }

        public int FindBundleId(string bundleName)
        {
            var count = bundleManifests.Count;
            for (var i = 0; i < count; i++)
            {
                var bundleManifest = bundleManifests[i];
                if (bundleManifest.bundleName == bundleName)
                {
                    return i;
                }
            }
            
            return -1;
        }
        
        public bool TryGetValueByAssetName(string assetName, out AssetManifest assetManifest)
        {
            foreach (var manifest in assetManifests.Values)
            {
                if (manifest.assetName == assetName)
                {
                    assetManifest = manifest;
                    return true;
                }
            }
            
            assetManifest = default;
            return false;
        }

        public bool TryGetValue(string loadName, out AssetManifest assetManifest)
        {
            loadName = GetLoadName(loadName);
            return assetManifests.TryGetValue(loadName, out assetManifest);
        }

        public bool TryGetValue(int id, out BundleManifest bundleManifest)
        {
            if (id >= 0 && id < bundleManifests.Count)
            {
                var temp = bundleManifests[id];
                bundleManifest = new BundleManifest(temp, GetBundleLoadPath(id, temp.bundleName));
                return true;
            }

            bundleManifest = default;
            return false;
        }
        
        public bool TryGetValue(string loadName, out BundleManifest bundleManifest)
        {
            loadName = GetLoadName(loadName);
            if (assetManifests.TryGetValue(loadName, out var assetManifest) && assetManifest.bundleIDs.Length > 0)
            {
                var id = assetManifest.bundleIDs[0];
                if (id >= 0 && id < bundleManifests.Count)
                {
                    var temp = bundleManifests[id];
                    bundleManifest = new BundleManifest(temp, GetBundleLoadPath(id, temp.bundleName));
                    return true;
                }
            }

            bundleManifest = default;
            return false;
        }

        public string GetLoadName(string loadName)
        {
            if (loadNameMap != null)
            {
                if (loadNameMap.TryGetValue(loadName, out var srcLoadName))
                {
                    return srcLoadName;
                }
            }

            return loadName;
        }
        
        public void Dispose()
        {
            version = null;
            downloadUrl = null;
            loadPath = null;
            downloadPath = null;
            downloadTempPath = null;

            assetsManifestHash = null;
            assetManifests = null;
            bundleManifests = null;
            updateBundles = null;
            assetsCatalogHash = null;
            assetsCatalog = new AssetsCatalog();
            
            loadNameMap = null;
        }
    }

    public readonly struct AssetManifest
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

    public readonly struct BundleManifest
    {
        public readonly string bundleName;
        public readonly string crc;
        public readonly int size;
        public readonly BundleEncryptionMethod encryptionMethod;
        public readonly byte encryptionKey;
        public readonly string loadPath;

        public BundleManifest(string bundleName, string crc, int size, BundleEncryptionMethod encryptionMethod, byte encryptionKey)
        {
            this.bundleName = bundleName;
            this.crc = crc;
            this.size = size;
            this.encryptionMethod = encryptionMethod;
            this.encryptionKey = encryptionKey;
            loadPath = null;
        }

        public BundleManifest(BundleManifest manifest, string loadPath)
        {
            bundleName = manifest.bundleName;
            crc = manifest.crc;
            size = manifest.size;
            encryptionMethod = manifest.encryptionMethod;
            encryptionKey = manifest.encryptionKey;
            this.loadPath = loadPath;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(bundleName, crc, encryptionMethod, encryptionKey);
        }

        public bool Equals(BundleManifest other)
        {
            return this == other;
        }

        public override bool Equals(object obj)
        {
            return obj is BundleManifest manifest && Equals(manifest);
        }

        public static bool operator ==(BundleManifest left, BundleManifest right)
        {
            return left.bundleName == right.bundleName && left.crc == right.crc &&
                   left.encryptionMethod == right.encryptionMethod && left.encryptionKey == right.encryptionKey;
        }

        public static bool operator !=(BundleManifest left, BundleManifest right)
        {
            return !(left == right);
        }
    }
}