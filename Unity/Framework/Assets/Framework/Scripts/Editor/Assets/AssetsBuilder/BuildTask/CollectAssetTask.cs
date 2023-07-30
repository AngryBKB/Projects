using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;

namespace Framework.Editor
{
    public class CollectAssetTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            var assetSettings = context.assetSettings;

            //collect all asset
            foreach (var group in assetSettings.groups)
            {
                group.CollectAssets(context);
            }

            //process scene asset
            if (context.assetSettings.packByFileForAllSceneData)
            {
                var sceneType = typeof(SceneAsset);
                var sceneInfos = new List<CollectAssetInfo>(8);
                foreach (var info in context.collectAssetInfos.Values)
                {
                    if (info.assetType != sceneType || info.dependAssets.Length == 0)
                    {
                        continue;
                    }

                    var bundleName = info.bundleName + context.assetSettings.GetSceneDataSuffix();
                    var assetPath = info.assetPath;
                    if (Path.HasExtension(assetPath))
                    {
                        assetPath = assetPath.Substring(0, assetPath.Length - Path.GetExtension(assetPath).Length);
                    }
                    
                    foreach (var dependAsset in info.dependAssets)
                    {
                        if (dependAsset.StartsWith(assetPath))
                        {
                            sceneInfos.Add(new CollectAssetInfo
                            {
                                assetPath = dependAsset,
                                assetType = AssetDatabase.GetMainAssetTypeAtPath(dependAsset),
                                entryPath = info.entryPath,
                                bundleName = bundleName,
                                dependAssets = Array.Empty<string>(),
                            });
                        }
                    }
                }

                for (var i = 0; i < sceneInfos.Count; i++)
                {
                    var sceneInfo = sceneInfos[i];
                    if (context.collectAssetInfos.TryGetValue(sceneInfo.assetPath, out var info))
                    {
                        if (info.isEditor)
                        {
                            continue;
                        }
                    }

                    context.collectAssetInfos[sceneInfo.assetPath] = sceneInfo;
                }
            }

            var buildAssetInfos = new Dictionary<string, BuildAssetInfo>(32);
            foreach (var info in context.collectAssetInfos.Values)
            {
                if (info.isEditor)
                {
                    continue;
                }
                
                var buildAssetInfo = new BuildAssetInfo
                {
                    assetPath = info.assetPath,
                    loadPath = context.ProcessLoadName(info.assetPath),
                    bundleName = context.ProcessBundleName(info.bundleName)
                };

                buildAssetInfos.Add(buildAssetInfo.assetPath, buildAssetInfo);
            }

            foreach (var info in context.collectAssetInfos.Values)
            {
                if (info.isEditor)
                {
                    continue;
                }
                
                var dependAssets = info.dependAssets;
                var dependAssetInfos = ListPool<BuildAssetInfo>.Get(dependAssets.Length);
                foreach (var dependAsset in dependAssets)
                {
                    if (buildAssetInfos.TryGetValue(dependAsset, out var buildAssetInfo))
                    {
                        dependAssetInfos.Add(buildAssetInfo);
                    }
                }
                
                buildAssetInfos[info.assetPath].dependAssetInfos = dependAssetInfos.ToArray();
                ListPool<BuildAssetInfo>.Release(dependAssetInfos);
            }
            
            //create build bundle info
            foreach (var info in buildAssetInfos.Values)
            {
                context.AddBuildAssetInfo(info);
            }
        }
    }
}