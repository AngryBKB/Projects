using System.Collections.Generic;
using UnityEditor;

namespace Framework.Editor
{
    public class CollectAssetTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            var assetSettings = context.assetSettings;

            //collect all asset
            var groupCount = assetSettings.groups.Length;
            for (var i = 0; i < groupCount; i++)
            {
                var group = assetSettings.groups[i];
                group.CollectAssets(context);
            }
            
            var buildAssetInfos = new Dictionary<string, BuildAssetInfo>(32);
            foreach (var info in context.collectAssetInfos.Values)
            {
                if (info.isEditor)
                {
                    continue;
                }

                var buildAssetInfo = new BuildAssetInfo()
                {
                    assetPath = info.assetPath,
                    assetType = info.assetType,
                    collectType = info.collectType,
                    loadPath = context.ProcessLoadName(info.assetPath),
                    bundleName = context.ProcessBundleName(info.bundleName)
                };

                buildAssetInfos.Add(info.assetPath, buildAssetInfo);
            }
            
            foreach (var info in context.collectAssetInfos.Values)
            {
                if (info.isEditor)
                {
                    continue;
                }

                var mainAssetInfo = buildAssetInfos[info.assetPath];
                
                var dependAssets = info.dependAssets;
                foreach (var dependAsset in dependAssets)
                {
                    if (!buildAssetInfos.TryGetValue(dependAsset, out var dependAssetInfo))
                    {
                        dependAssetInfo = new BuildAssetInfo
                        {
                            assetPath = dependAsset,
                            assetType = AssetDatabase.GetMainAssetTypeAtPath(dependAsset),
                            collectType = CollectType.DependCollect,
                            bundleName = context.ProcessBundleName(dependAsset),
                        };

                        buildAssetInfos.Add(dependAsset, dependAssetInfo);
                    }

                    mainAssetInfo.AddDependAssetInfo(dependAssetInfo);
                    dependAssetInfo.AddReferenceAssetInfo(mainAssetInfo);
                }
            }

            var sceneType = typeof(SceneAsset);
            var shareAssetInfos = new Dictionary<string, List<BuildAssetInfo>>();
            foreach (var info in buildAssetInfos.Values)
            {
                if (info.collectType != CollectType.DependCollect || info.referenceBundleName == null || info.referenceBundleName.Length == 0)
                {
                    continue;
                }

                if (info.referenceBundleName.Length == 1)
                {
                    if (info.referenceAsstInfos[0].assetType != sceneType)
                    {
                        info.bundleName = info.referenceBundleName[0];
                        continue;
                    }
                }

                var key = info.referenceKey;
                if (!shareAssetInfos.TryGetValue(key, out var infos))
                {
                    infos = new List<BuildAssetInfo>();
                    shareAssetInfos.Add(key, infos);
                }

                infos.Add(info);
            }

            foreach (var kv in shareAssetInfos)
            {
                var bundleName = context.ProcessShareBundleName(kv.Value[0].bundleName);
                foreach (var info in kv.Value)
                {
                    info.bundleName = bundleName;
                }
            }
            
            //create build bundle info
            foreach (var info in buildAssetInfos.Values)
            {
                if (info.canBuild)
                {
                    context.AddBuildAssetInfo(info);
                }
            }
        }
    }
}