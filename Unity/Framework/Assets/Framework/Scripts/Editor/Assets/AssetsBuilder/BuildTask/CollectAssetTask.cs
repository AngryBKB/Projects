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
            var groupCount = assetSettings.groups.Length;
            for (var i = 0; i < groupCount; i++)
            {
                var group = assetSettings.groups[i];
                group.CollectAssets(context);
            }
            
            //process scene asset
            var sceneType = typeof(SceneAsset);
            // if (assetSettings.packSingleFileForSceneData)
            // {
            //     var sceneInfos = new List<CollectAssetInfo>(8);
            //     foreach (var info in context.collectAssetInfos.Values)
            //     {
            //         if (info.assetType != sceneType || info.dependAssets.Length == 0)
            //         {
            //             continue;
            //         }
            //
            //         var assetPath = info.assetPath;
            //         if (Path.HasExtension(assetPath))
            //         {
            //             assetPath = assetPath.Substring(0, assetPath.Length - Path.GetExtension(assetPath).Length);
            //         }
            //
            //         var bundleName = context.ProcessSceneDataBundleName(info.bundleName);
            //         foreach (var dependAsset in info.dependAssets)
            //         {
            //             if (!dependAsset.StartsWith(assetPath))
            //             {
            //                 continue;
            //             }
            //             
            //             if (context.collectAssetInfos.TryGetValue(dependAsset, out var collectInfo))
            //             {
            //                 if (collectInfo.bundleName == info.bundleName)
            //                 {
            //                     collectInfo.bundleName = dependAsset;
            //                     sceneInfos.Add(collectInfo);
            //                 }
            //             }
            //             else
            //             {
            //                 sceneInfos.Add(new CollectAssetInfo
            //                 {
            //                     assetPath = dependAsset,
            //                     assetType = AssetDatabase.GetMainAssetTypeAtPath(dependAsset),
            //                     collectType = CollectType.DependCollect,
            //                     entryPath = info.entryPath,
            //                     bundleName = bundleName,
            //                     dependAssets = Array.Empty<string>(),
            //                 });
            //             }
            //         }
            //     }
            //
            //     for (var i = 0; i < sceneInfos.Count; i++)
            //     {
            //         var sceneInfo = sceneInfos[i];
            //         context.collectAssetInfos[sceneInfo.assetPath] = sceneInfo;
            //     }
            // }
            
            //collect depend asset
            var dependCollectAssetInfos = new Dictionary<string, CollectAssetInfo>(32);
            foreach (var info in context.collectAssetInfos.Values)
            {
                foreach (var dependAsset in info.dependAssets)
                {
                    if (context.collectAssetInfos.ContainsKey(dependAsset) || dependCollectAssetInfos.ContainsKey(dependAsset))
                    {
                        continue;
                    }

                    dependCollectAssetInfos.Add(dependAsset, new CollectAssetInfo
                    {
                        assetPath = dependAsset,
                        assetType = AssetDatabase.GetMainAssetTypeAtPath(dependAsset),
                        collectType = CollectType.DependCollect,
                        entryPath = info.entryPath,
                        bundleName = dependAsset,
                        dependAssets = Array.Empty<string>(),
                    });
                }
            }

            foreach (var info in dependCollectAssetInfos.Values)
            {
                context.AddCollectAssetInfo(info);
            }

            var buildAssetInfos = new Dictionary<string, BuildAssetInfo>(32);
            foreach (var info in context.collectAssetInfos.Values)
            {
                if (info.isEditor)
                {
                    continue;
                }
                
                buildAssetInfos.Add(info.assetPath, new BuildAssetInfo
                {
                    assetPath = info.assetPath,
                    assetType = info.assetType,
                    collectType = info.collectType,
                    loadPath = context.ProcessLoadName(info.assetPath),
                    bundleName = context.ProcessBundleName(info.bundleName)
                });
            }

            foreach (var info in context.collectAssetInfos.Values)
            {
                if (info.isEditor)
                {
                    continue;
                }
                
                var dependAssets = info.dependAssets;
                
                BuildAssetInfo[] dependAssetInfos;
                var count = dependAssets.Length;
                if (count > 0)
                {
                    dependAssetInfos = new BuildAssetInfo[count];
                    for (var i = 0; i < count; i++)
                    {
                        var dependAsset = dependAssets[i];
                        if (buildAssetInfos.TryGetValue(dependAsset, out var buildAssetInfo))
                        {
                            dependAssetInfos[i] = buildAssetInfo;
                        }
                        else
                        {
                            throw new Exception($"not exist asset in build asset info {dependAsset}");
                        }
                    }
                }
                else
                {
                    dependAssetInfos = Array.Empty<BuildAssetInfo>(); 
                }

                buildAssetInfos[info.assetPath].dependAssetInfos = dependAssetInfos;
            }

            foreach (var info in buildAssetInfos.Values)
            {
                foreach (var dependAsset in info.dependAssetInfos)
                {
                    dependAsset.AddRefrenceAssetInfo(info);
                }
            }

            foreach (var info in buildAssetInfos.Values)
            {
                if (info.collectType != CollectType.DependCollect || info.refrenceBundleName == null || info.refrenceBundleName.Length == 0)
                {
                    continue;
                }

                if (info.refrenceBundleName.Length == 1)
                {
                    if (info.refrenceAsstInfos[0].assetType != sceneType)
                    {
                        info.bundleName = info.refrenceBundleName[0];
                    }
                }
                else
                {
                    info.bundleName = context.ProcessShareBundleName(info.bundleName);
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