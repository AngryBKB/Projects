using System;
using System.Collections.Generic;
using Framework.Core;
using Framework.Pool;

namespace Framework.Editor
{
    public class CreateManifestTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            var manifest = new AssetsManifest();
            var buildTarget = context.buildParameters.buildTarget;

            var assetSettings = context.assetSettings;
            manifest.SetVersion(assetSettings.version);
            manifest.SetDownloadUrl(assetSettings.GetDownloadUrl(buildTarget));
            manifest.SetLoadPath(assetSettings.GetLoadPath(buildTarget));
            manifest.SetDownloadPath(assetSettings.GetDownloadPath(buildTarget));
            manifest.SetDownloadTempPath(assetSettings.GetDownloadTempPath(buildTarget));

            //create bundle manifest
            var buildBundleInfos = context.buildBundleInfos;
            var bundleManifests = new List<BundleManifest>(buildBundleInfos.Count);
            foreach (var info in buildBundleInfos.Values)
            {
                var bundleManifest = new BundleManifest(info.bundleName, info.crc, info.size, info.encryptionMethod, info.encryptionKey);
                bundleManifests.Add(bundleManifest);
            }

            manifest.SetBundleManifests(bundleManifests);

            var assetManifests = new Dictionary<string, AssetManifest>(128);
            switch (context.assetSettings.buildPipeline)
            {
                case BuildPipeline.Builtin:
                {
                    foreach (var bundleInfo in buildBundleInfos.Values)
                    {
                        foreach (var assetInfo in bundleInfo.assetInfos)
                        {
                            if (assetInfo.collectType == CollectType.MainCollect)
                            {
                                var bundleIDs = ListPool<int>.Get();
                                FindBundleIDs(bundleManifests, assetInfo, bundleIDs);
                                var assetManifest = new AssetManifest(assetInfo.loadPath, assetInfo.assetPath, bundleIDs.ToArray());

                                var loadName = assetManifest.loadName;
                                assetManifests.Add(loadName, assetManifest);
                                if (context.assetSettings.canLoadAssetWithoutExtension)
                                {
                                    var loadNameWithoutExtension = context.ProcessLoadName(assetInfo.assetPath, true);
                                    if (!string.Equals(loadName, loadNameWithoutExtension, StringComparison.Ordinal))
                                    {
                                        assetManifests.Add(loadNameWithoutExtension, new AssetManifest(loadNameWithoutExtension, assetInfo.assetPath, bundleIDs.ToArray()));
                                    }
                                }
                                
                                ListPool<int>.Release(bundleIDs);
                            }
                        }
                    }
                }
                    break;
                case BuildPipeline.Scriptable:
                {
                    var results = context.unityResults;
                    var builtInShaderName = context.assetSettings.GetBuiltInShaderName();
                    var builtInResourceName = context.assetSettings.GetBuiltInResourceName();
                    var updateShaderInfos = new HashSet<string>(64);
                    var updateResourceInfos = new HashSet<string>(64);
                    foreach (var bundleInfo in results.BundleInfos)
                    {
                        var dependencies = bundleInfo.Value.Dependencies;
                        if (dependencies == null || dependencies.Length == 0)
                        {
                            continue;
                        }
                        
                        var b1 = false;
                        var b2 = false;
                        foreach (var dependency in dependencies)
                        {
                            if (!b1 && dependency == builtInShaderName)
                            {
                                b1 = true;
                                updateShaderInfos.Add(bundleInfo.Key);
                            }

                            if (!b2 && dependency == builtInResourceName)
                            {
                                b2 = true;
                                updateResourceInfos.Add(bundleInfo.Key);
                            }

                            if (b1 && b2)
                            {
                                break;
                            }
                        }
                    }

                    var shaderID = GetBundleID(manifest, builtInShaderName);
                    var resourceID = GetBundleID(manifest, builtInResourceName);

                    foreach (var bundleInfo in buildBundleInfos.Values)
                    {
                        foreach (var assetInfo in bundleInfo.assetInfos)
                        {
                            if (assetInfo.collectType == CollectType.MainCollect)
                            {
                                var bundleIDs = ListPool<int>.Get();
                                FindBundleIDs(bundleManifests, assetInfo, bundleIDs);
                                if (shaderID >= 0 && updateShaderInfos.Contains(assetInfo.bundleName) && !bundleIDs.Contains(shaderID))
                                {
                                    bundleIDs.Add(shaderID);
                                }

                                if (resourceID >= 0 && updateResourceInfos.Contains(assetInfo.bundleName) && !bundleIDs.Contains(resourceID))
                                {
                                    bundleIDs.Add(resourceID);
                                }

                                var assetManifest = new AssetManifest(assetInfo.loadPath, assetInfo.assetPath, bundleIDs.ToArray());
                                
                                var loadName = assetManifest.loadName;
                                assetManifests.Add(loadName, assetManifest);
                                if (context.assetSettings.canLoadAssetWithoutExtension)
                                {
                                    var loadNameWithoutExtension = context.ProcessLoadName(assetInfo.assetPath, true);
                                    if (!string.Equals(loadName, loadNameWithoutExtension, StringComparison.Ordinal))
                                    {
                                        assetManifests.Add(loadNameWithoutExtension, new AssetManifest(loadNameWithoutExtension, assetInfo.assetPath, bundleIDs.ToArray()));
                                    }
                                }
                                
                                ListPool<int>.Release(bundleIDs);
                            }
                        }
                    }
                }
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            manifest.SetAssetManifests(assetManifests);

            var buffer = new BinaryBuffer(1024);
            manifest.OnSerialize(buffer);
            IOUtility.WriteAllBytes($"{context.buildOutputPath}/{AssetsManifest.AssetsManifestName}", buffer);

            context.SetAssetsManifest(manifest);
            context.End();
        }

        private static void FindBundleIDs(List<BundleManifest> bundleManifests, BuildAssetInfo info, List<int> bundleIDs)
        {
            for (var i = 0; i < bundleManifests.Count; i++)
            {
                var bundleManifest = bundleManifests[i];
                if (bundleManifest.bundleName == info.bundleName)
                {
                    bundleIDs.Add(i);
                    break;
                }
            }

            var dependAssetInfos = info.dependAssetInfos;
            if (dependAssetInfos != null)
            {
                foreach (var assetInfo in dependAssetInfos)
                {
                    if (assetInfo.bundleName == info.bundleName)
                    {
                        continue;
                    }

                    var id = GetBundleID(bundleManifests, assetInfo.bundleName);
                    if (!bundleIDs.Contains(id))
                    {
                        bundleIDs.Add(id);
                    }
                }   
            }
        }

        private static int GetBundleID(AssetsManifest manifest, string bundleName)
        {
            return GetBundleID(manifest.GetBundleManifests(), bundleName);
        }

        private static int GetBundleID(List<BundleManifest> bundleManifests, string bundleName)
        {
            for (var i = 0; i < bundleManifests.Count; i++)
            {
                var bundleManifest = bundleManifests[i];
                if (bundleName == bundleManifest.bundleName)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}