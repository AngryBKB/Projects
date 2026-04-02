using System.Collections.Generic;
using Framework.Logger;
using UnityEditor;

namespace Framework.Editor
{
    public class CollectAssetTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            var assetSettings = context.assetSettings;

            //collect all asset
            var groups = assetSettings.GetGroups();
            var groupCount = groups.Length;
            for (var i = 0; i < groupCount; i++)
            {
                var group = groups[i];
                if (group == null)
                {
                    Log.WarningFormat("group is null: {0}", i);
                    continue;
                }

                group.CollectAssets(context);
            }

            var collectAssetInfos = context.collectAssetInfos;
            var collectAssetsCount = collectAssetInfos.Count;
            foreach (var info in collectAssetInfos.Values)
            {
                if (info.dependAssets != null)
                {
                    collectAssetsCount = info.dependAssets.Length;
                }
            }
            
            var buildAssetInfos = new Dictionary<string, BuildAssetInfo>(collectAssetsCount);
            foreach (var info in collectAssetInfos.Values)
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
                    loadName = context.ProcessLoadName(info.assetPath),
                    bundleName = context.ProcessBundleName(info.bundleName)
                };

                buildAssetInfos.Add(info.assetPath, buildAssetInfo);
            }
            
            foreach (var info in collectAssetInfos.Values)
            {
                if (info.isEditor)
                {
                    continue;
                }

                var mainAssetInfo = buildAssetInfos[info.assetPath];
                
                var dependAssets = info.dependAssets;
                foreach (var dependAsset in dependAssets)
                {
                    if (collectAssetInfos.TryGetValue(dependAsset, out var temp) && temp.isEditor)
                    {
                        continue;
                    }
                    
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
            var shareAssetInfos = new Dictionary<string, List<BuildAssetInfo>>(32);
            foreach (var info in buildAssetInfos.Values)
            {
                if (info.collectType != CollectType.DependCollect)
                {
                    continue;
                }

                var referenceBundleName = info.referenceBundleName;
                if (referenceBundleName == null)
                {
                    continue;
                }

                var length = referenceBundleName.Length;
                if (length == 0)
                {
                    continue;
                }
                
                if (length == 1 && info.referenceAsstInfos[0].assetType != sceneType)
                {
                    info.bundleName = referenceBundleName[0];
                }
                else
                {
                    var key = info.referenceKey;
                    if (!shareAssetInfos.TryGetValue(key, out var infos))
                    {
                        infos = new List<BuildAssetInfo>();
                        shareAssetInfos.Add(key, infos);
                    }

                    infos.Add(info);
                }
            }

            foreach (var infos in shareAssetInfos.Values)
            {
                var bundleName = context.ProcessShareBundleName(infos[0].bundleName);
                infos[0].bundleName = bundleName;

                var count = infos.Count;
                for (var i = 1; i < count; i++)
                {
                    infos[i].bundleName = bundleName;
                }
            }
            
            //create build bundle info
            context.InitBuildBundleInfos(buildAssetInfos.Count);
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