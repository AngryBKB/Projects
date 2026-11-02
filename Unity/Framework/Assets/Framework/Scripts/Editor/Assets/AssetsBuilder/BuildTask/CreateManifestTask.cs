using System;
using Framework.Core;
using Framework.Pool;
using System.Collections.Generic;
using Framework.Logger;

namespace Framework.Editor
{
    public class CreateManifestTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            var manifest = new AssetsManifest();
            var buildTarget = context.buildParameters.buildTarget;

            var assetSettings = context.assetSettings;
            manifest.SetVersion(assetSettings.GetVersion());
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

            var assetManifests = new Dictionary<string, AssetManifest>(1024);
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
                                
                                var assetManifest = new AssetManifest(assetInfo.loadName, assetInfo.assetPath, bundleIDs.ToArray());
                                assetManifests.Add(assetManifest.loadName, assetManifest);
                                ProcessOtherLoadName(context, manifest, assetInfo);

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

                                var assetManifest = new AssetManifest(assetInfo.loadName, assetInfo.assetPath, bundleIDs.ToArray());
                                assetManifests.Add(assetManifest.loadName, assetManifest);
                                ProcessOtherLoadName(context, manifest, assetInfo);
                                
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

            using var buffer = BinaryBufferPool.Get();
            manifest.OnSerialize(buffer);
            IOUtility.WriteAllBytes(PathUtility.Combine(context.buildOutputPath, AssetsManifest.AssetsManifestName), buffer);

            context.SetAssetsManifest(manifest);
            context.End();
        }

        private static void ProcessOtherLoadName(BuildContext context, AssetsManifest manifest, BuildAssetInfo assetInfo)
        {
            if (context.assetSettings.canLoadAssetWithoutExtension)
            {
                var loadNameWithoutExtension = context.ProcessLoadName(assetInfo.assetPath, true);
                AddLoadName(manifest, assetInfo, loadNameWithoutExtension);
            }

            if (context.assetSettings.canLoadAssetWithAssetPath)
            {
                AddLoadName(manifest, assetInfo, assetInfo.assetPath);
            }
        }

        private static void AddLoadName(AssetsManifest manifest, BuildAssetInfo assetInfo, string otherLoadName)
        {
            var loadName = assetInfo.loadName;
            if (!string.Equals(loadName, otherLoadName, StringComparison.Ordinal))
            {
                if (!manifest.AddLoadName(otherLoadName, loadName, out var errorName))
                {
                    throw new Exception($"exist same load name({otherLoadName}): {loadName} {errorName}");
                }
            }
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
            return GetBundleID(manifest.GetBundleManifests(), bundleName, false);
        }

        private static int GetBundleID(List<BundleManifest> bundleManifests, string bundleName, bool exceptionIfNotFound = true)
        {
            for (var i = 0; i < bundleManifests.Count; i++)
            {
                var bundleManifest = bundleManifests[i];
                if (bundleName == bundleManifest.bundleName)
                {
                    return i;
                }
            }

            if (exceptionIfNotFound)
            {
                throw new Exception("can not find bundle id for bundle name(" + bundleName + ")");
            }
            
            return -1;
        }
    }
}