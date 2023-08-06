using System;
using System.Collections.Generic;
using System.IO;
using Framework.Core;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    public class BuildContext
    {
        public BuildParameters buildParameters { get; private set; }
        public long startTime { get; private set; }
        public int buildTime { get; private set; }
        public string rootEntryPath { get; private set; }
        public AssetBundleManifest unityManifest { get; private set; }
        public Dictionary<string, CollectAssetInfo> collectAssetInfos { get; private set; }
        public Dictionary<string, BuildBundleInfo> buildBundleInfos { get; private set; }
        public AssetsManifest assetsManifest { get; private set; }
        
        public AssetSettings assetSettings
        {
            get
            {
                return buildParameters.assetSettings;
            }
        }

        public string buildPipelinePath
        {
            get
            {
                return assetSettings.evaluatedBuildPath + " Pipeline";
            }
        }

        public string buildOutputPath
        {
            get
            {
                return assetSettings.evaluatedBuildPath;
            }
        }

        public string assetLogFile
        {
            get
            {
                return AssetSettings.AssetLogFile;
            }
        }

        public void Init(BuildParameters parameters)
        {
            buildParameters = parameters;
            collectAssetInfos = new Dictionary<string, CollectAssetInfo>(64);
            buildBundleInfos = new Dictionary<string, BuildBundleInfo>(64);

            startTime = DateTime.Now.Ticks;
            rootEntryPath = assetSettings.rootEntryPath;
        }

        public void End()
        {
            buildTime = (int)(DateTime.Now.Ticks - startTime);
        }

        public void AddCollectAssetInfo(CollectAssetInfo info)
        {
            var assetPath = info.assetPath;
            if (collectAssetInfos.ContainsKey(assetPath))
            {
                if (collectAssetInfos[assetPath].Compare(info))
                {
                    Debug.LogError($"already exist collect asset info {info.assetPath}");
                    return;
                }
            }

            collectAssetInfos[assetPath] = info;
        }

        public void AddBuildAssetInfo(BuildAssetInfo info)
        {
            if (!buildBundleInfos.TryGetValue(info.bundleName, out var bundleInfo))
            {
                bundleInfo = new BuildBundleInfo
                {
                    bundleName = info.bundleName
                };
            }

            bundleInfo.AddBuildAssetInfo(info);
            buildBundleInfos[bundleInfo.bundleName] = bundleInfo;
        }
        
        public AssetBundleBuild[] GetPipelineBuilds()
        {
            var builds = new AssetBundleBuild[buildBundleInfos.Count];
            
            var i = 0;
            foreach (var info in buildBundleInfos.Values)
            {
                builds[i] = info.CreatePipelineBuild(this);
                i += 1;
            }

            return builds;
        }

        public string[] GetDependAssets(string assetPath)
        {
            var depends = AssetDatabase.GetDependencies(assetPath, true);
            if (depends.Length <= 1)
            {
                return Array.Empty<string>();
            }

            var list = ListPool<string>.Get(depends.Length - 1);
            for (var i = 0; i < depends.Length; i++)
            {
                var depend = depends[i];
                if (depend == assetPath)
                {
                    continue;
                }
                
                if (!IsValidAsset(depend))
                {
                    continue;
                }

                var type = AssetDatabase.GetMainAssetTypeAtPath(depend);
                if (!IsValidAsset(type))
                {
                    continue;
                }

                list.Add(depend);
            }

            var result = list.ToArray();
            ListPool<string>.Release(list);

            return result;
        }

        public string ProcessLoadName(string assetPath)
        {
            if (assetSettings.assetLoadNameRemoveRootEntryPath && !string.IsNullOrEmpty(rootEntryPath) && assetPath.StartsWith(rootEntryPath))
            {
                assetPath = assetPath.Substring(rootEntryPath.Length);
            }

            return assetPath;
        }

        public string ProcessSceneDataBundleName(string bundleName)
        {
            return bundleName + assetSettings.GetSceneDataSuffix();
        }

        public string ProcessBundleName(string bundleName)
        {
            if (assetSettings.replaceExtensionSeparatorCharWith != '.' && Path.HasExtension(bundleName))
            {
                var extension = Path.GetExtension(bundleName);
                var replaceExtension = extension.Replace('.', assetSettings.replaceExtensionSeparatorCharWith);
                bundleName = bundleName.Substring(0, bundleName.Length - extension.Length) + replaceExtension;
            }
            
            if (assetSettings.bundleNamingRemoveRootEntryPath && !string.IsNullOrEmpty(rootEntryPath) && bundleName.StartsWith(rootEntryPath))
            {
                bundleName = bundleName.Substring(rootEntryPath.Length);
            }

            return bundleName.ToLower();
        }

        public string ProcessShareBundleName(string bundleName)
        {
            return bundleName + assetSettings.GetShareAssetSuffix();
        }

        public void SetUnityManifest(AssetBundleManifest manifest)
        {
            unityManifest = manifest;
        }

        public void SetAssetsManifest(AssetsManifest manifest)
        {
            assetsManifest = manifest;
        }
        
        public bool IsValidAsset(string assetPath)
        {
            if (AssetDatabase.IsValidFolder(assetPath))
            {
                return false;
            }
            
            if (!assetSettings.IsValidAsset(assetPath))
            {
                return false;
            }

            return true;
        }

        public bool IsValidAsset(Type assetType)
        {
            return assetSettings.IsValidAsset(assetType);
        }
    }
}