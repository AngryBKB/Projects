using System;
using System.Collections.Generic;
using System.IO;
using Framework.Core;
using Framework.Logger;
using Framework.Pool;
using UnityEditor;
using UnityEditor.Build.Pipeline.Interfaces;
using UnityEngine;

namespace Framework.Editor
{
    public class BuildContext
    {
        public BuildParameters buildParameters { get; private set; }
        public long startTime { get; private set; }
        public long buildTime { get; private set; }
        public string rootEntryPath { get; private set; }
        public AssetBundleManifest unityManifest { get; private set; }
        public IBundleBuildResults unityResults { get; private set; }
        public AssetsManifest assetsManifest { get; private set; }
        public Dictionary<string, CollectAssetInfo> collectAssetInfos { get; private set; }
        public Dictionary<string, BuildBundleInfo> buildBundleInfos { get; private set; }
        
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
                return StringUtility.Format("{0} Pipeline", buildOutputPath);
            }
        }

        public string buildOutputPath
        {
            get
            {
                return assetSettings.GetBuildAssetsPath(buildParameters.buildTarget);
            }
        }

        public void Init(BuildParameters parameters)
        {
            buildParameters = parameters;
            collectAssetInfos = new Dictionary<string, CollectAssetInfo>(64);
            //buildBundleInfos = new Dictionary<string, BuildBundleInfo>(64);

            rootEntryPath = assetSettings.rootEntryPath;
        }

        public void InitBuildBundleInfos(int count)
        {
            buildBundleInfos = new Dictionary<string, BuildBundleInfo>(count);
        }

        public void Start()
        {
            startTime = DateTime.Now.Ticks;
        }

        public void End()
        {
            buildTime = DateTime.Now.Ticks - startTime;
        }

        public void AddCollectAssetInfo(CollectAssetInfo info)
        {
            var assetPath = info.assetPath;
            if (collectAssetInfos.TryGetValue(assetPath, out var assetInfo))
            {
                if (assetInfo.isEditor)
                {
                    return;
                }

                if (!info.isEditor && assetInfo.Compare(info))
                {
                    Log.WarningFormat("already exist collect asset info {0}", assetPath);
                    return;
                }
            }

            collectAssetInfos[assetPath] = info;
        }

        public void AddBuildAssetInfo(BuildAssetInfo info)
        {
            var bundleName = info.bundleName;
            if (!buildBundleInfos.TryGetValue(bundleName, out var bundleInfo))
            {
                bundleInfo = new BuildBundleInfo
                {
                    bundleName = bundleName
                };

                buildBundleInfos.Add(bundleName, bundleInfo);
            }

            bundleInfo.AddBuildAssetInfo(info);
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
            var count = depends.Length;
            if (count <= 1)
            {
                return Array.Empty<string>();
            }

            var list = ListPool<string>.Get();
            for (var i = 0; i < count; i++)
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

        public string ProcessLoadName(string assetPath, bool removeExtension = false)
        {
            if (assetSettings.assetLoadNameRemoveRootEntryPath && !string.IsNullOrEmpty(rootEntryPath) && assetPath.StartsWith(rootEntryPath))
            {
                assetPath = assetPath.Substring(rootEntryPath.Length);
            }

            if (removeExtension && Path.HasExtension(assetPath))
            {
                var extension = Path.GetExtension(assetPath);
                assetPath = assetPath.Substring(0, assetPath.Length - extension.Length);
            }

            return assetPath;
        }

        public string ProcessBundleName(string bundleName)
        {
            if (assetSettings.bundleNamingRemoveRootEntryPath && !string.IsNullOrEmpty(rootEntryPath) && bundleName.StartsWith(rootEntryPath))
            {
                bundleName = bundleName.Substring(rootEntryPath.Length);
            }
            
            if (assetSettings.replaceExtensionChar != '.')
            {
                // var extension = Path.GetExtension(bundleName);
                // var replaceExtension = extension.Replace('.', assetSettings.replaceExtensionChar);
                // bundleName = bundleName.Substring(0, bundleName.Length - extension.Length) + replaceExtension;
                bundleName = bundleName.Replace('.', assetSettings.replaceExtensionChar);
            }

            return bundleName.ToLower();
        }

        public string ProcessShareBundleName(string bundleName)
        {
            return bundleName + assetSettings.GetShareAssetSuffix();
        }

        public BuildAssetBundleOptions GetBuildOptions()
        {
            var options = BuildAssetBundleOptions.None;
            options |= BuildAssetBundleOptions.StrictMode;
            
            // if (buildParameters.force)
            // {
            //     options |= BuildAssetBundleOptions.ForceRebuildAssetBundle;
            // }

            var compressMethod = assetSettings.compressMethod;
            switch (compressMethod)
            {
                case CompressMethod.Uncompressed:
                    options |= BuildAssetBundleOptions.UncompressedAssetBundle;
                    break;
                case CompressMethod.LZMA:
                    //ignore
                    break;
                case CompressMethod.LZ4:
                    options |= BuildAssetBundleOptions.ChunkBasedCompression;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            options |= BuildAssetBundleOptions.DisableLoadAssetByFileName;
            options |= BuildAssetBundleOptions.DisableLoadAssetByFileNameWithExtension;

            return options;
        }

        public UnityEditor.Build.Pipeline.BundleBuildParameters GetSBPBuildParameters()
        {
            var buildTarget = buildParameters.buildTarget;
            var buildTargetGroup = UnityEditor.BuildPipeline.GetBuildTargetGroup(buildTarget);
            var parameters = new UnityEditor.Build.Pipeline.BundleBuildParameters(buildTarget, buildTargetGroup, buildPipelinePath);
           
            var compressMethod = assetSettings.compressMethod;
            switch (compressMethod)
            {
                case CompressMethod.Uncompressed:
                    parameters.BundleCompression = BuildCompression.Uncompressed;
                    break;
                case CompressMethod.LZMA:
                    parameters.BundleCompression = BuildCompression.LZMA;
                    break;
                case CompressMethod.LZ4:
                    parameters.BundleCompression = BuildCompression.LZ4;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            parameters.UseCache = !buildParameters.force;
            parameters.WriteLinkXML = true;

            return parameters;
        }

        public void SetUnityManifest(AssetBundleManifest manifest)
        {
            unityManifest = manifest;
        }

        public void SetBuildResults(IBundleBuildResults results)
        {
            unityResults = results;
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

        public void Clear()
        {
            unityManifest = null;
            unityResults = null;
            assetsManifest = null;
            collectAssetInfos = null;
            buildBundleInfos = null;
        }
    }
}