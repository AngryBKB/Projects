using System.Collections.Generic;
using Framework.Core;

namespace Framework.Editor
{
    public class CreateManifestTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            var manifest = new AssetsManifest();

            var assetSettings = context.assetSettings;
            manifest.SetVersion(assetSettings.version);
            manifest.SetDownloadUrl(assetSettings.evaluatedDownloadUrl);
            manifest.SetLoadPath(assetSettings.evaluatedLoadPath);
            manifest.SetDownloadPath(assetSettings.evaluatedDownloadPath);

            //create bundle manifest
            var bundleManifests = new List<BundleManifest>(32);
            foreach (var info in context.buildBundleInfos.Values)
            {
                var bundleManifest = new BundleManifest
                {
                    bundleName = info.bundleName,
                    fileSize = info.fileSize,
                    encryptionMethod = info.encryptionMethod,
                    encryptionKey = info.encryptionKey,
                };
                
                bundleManifests.Add(bundleManifest);
            }

            manifest.SetBundleManifests(bundleManifests);

            var assetManifests = new Dictionary<string, AssetManifest>(32);
            foreach (var bundleInfo in context.buildBundleInfos.Values)
            {
                foreach (var assetInfo in bundleInfo.assetInfos)
                {
                    if (assetInfo.collectType == CollectType.MainCollect)
                    {
                        var bundleIDs = FindBundleIDs(bundleManifests, assetInfo);
                        var assetManifest = new AssetManifest(assetInfo.loadPath, assetInfo.assetPath, bundleIDs);
                        assetManifests.Add(assetManifest.loadName, assetManifest);
                    }
                }
            }

            manifest.SetAssetManifests(assetManifests);

            var buffer = new BinaryBuffer(1024);
            manifest.OnSerialize(buffer);
            IOUtility.WriteAllBytes($"{context.buildOutputPath}/{AssetsManifest.AssetsManifestName}", buffer);
        }

        private static int[] FindBundleIDs(List<BundleManifest> bundleManifests, BuildAssetInfo info)
        {
            var bundleIDs = ListPool<int>.Get();
            for (var i = 0; i < bundleManifests.Count; i++)
            {
                var bundleManifest = bundleManifests[i];
                if (bundleManifest.bundleName == info.bundleName)
                {
                    bundleIDs.Add(i);
                    break;
                }
            }
            
            for (var i = 0; i < bundleManifests.Count; i++)
            {
                var bundleManifest = bundleManifests[i];
                foreach (var assetInfo in info.dependAssetInfos)
                {
                    if (assetInfo.bundleName == info.bundleName)
                    {
                        continue;
                    }
                    
                    if (assetInfo.bundleName == bundleManifest.bundleName)
                    {
                        bundleIDs.Add(i);
                        break;
                    }
                }
            }

            var result = bundleIDs.ToArray();
            ListPool<int>.Release(bundleIDs);

            return result;
        }
    }
}