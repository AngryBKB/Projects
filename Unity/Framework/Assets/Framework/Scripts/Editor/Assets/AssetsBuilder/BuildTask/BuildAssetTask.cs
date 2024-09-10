using System;
using System.Collections.Generic;
using System.IO;
using Framework.Core;
using Framework.Pool;
using UnityEditor;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Tasks;
using UnityEditor.U2D;

namespace Framework.Editor
{
    public class BuildAssetTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            switch (context.assetSettings.buildPipeline)
            {
                case BuildPipeline.Builtin:
                    Build(context);
                    break;
                case BuildPipeline.Scriptable:
                    BuildSBP(context);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private static void Build(BuildContext context)
        {
            var builds = context.GetPipelineBuilds();

            var outputPath = context.buildPipelinePath;
            Directory.CreateDirectory(outputPath);

            var buildTarget = context.buildParameters.buildTarget;
            SpriteAtlasUtility.PackAllAtlases(buildTarget);
            var manifest = UnityEditor.BuildPipeline.BuildAssetBundles(outputPath, builds, context.GetBuildOptions(), buildTarget);
            if (manifest == null)
            {
                throw new Exception("Unity build error");
            }

            context.SetUnityManifest(manifest);

            //remove unused asset bundle
            var usedFiles = Array.ConvertAll(builds, build => AssetBundleNameWithVariant(build.assetBundleName, build.assetBundleVariant));
            var temps = new string[] { AssetSettings.AssetsLinkXmlFile, Path.GetFileName(outputPath) };
            ArrayUtility.AddRange(ref usedFiles, temps);
            if (!context.buildParameters.force)
            {
                BuildHelper.RemoveBundleFiles(outputPath, usedFiles);
            }

            temps[0] = AssetsManifest.AssetsManifestName;
            temps[1] = AssetsReporter.AssetsReporterFile;
            ArrayUtility.AddRange(ref usedFiles, temps);
            BuildHelper.RemoveBundleFiles(context.buildOutputPath, usedFiles, false);
        }

        private static void BuildSBP(BuildContext context)
        {
            var builds = context.GetPipelineBuilds();

            var outputPath = context.buildPipelinePath;
            Directory.CreateDirectory(outputPath);

            var content = new BundleBuildContent(context.GetPipelineBuilds());
            var parameters = context.GetSBPBuildParameters();
            var builtInShaderName = context.assetSettings.GetBuiltInShaderName();
            var builtInResourceName = context.assetSettings.GetBuiltInResourceName();
            var tasks = CreateTasks(builtInShaderName, builtInResourceName);
            var code = ContentPipeline.BuildAssetBundles(parameters, content, out var results, tasks);
            if (code < ReturnCode.Success)
            {
                throw new Exception($"Unity build error {code}");
            }

            context.SetBuildResults(results);
            
            //remove unused asset bundle
            var temps = ListPool<string>.Get(4);
            var usedFiles = Array.ConvertAll(builds, build => AssetBundleNameWithVariant(build.assetBundleName, build.assetBundleVariant));
            if (results.BundleInfos.ContainsKey(builtInShaderName))
            {
                temps.Add(builtInShaderName);
                context.AddBuildAssetInfo(new BuildAssetInfo()
                {
                    bundleName = builtInShaderName,
                    collectType = CollectType.DependCollect,
                });
            }
            
            if (results.BundleInfos.ContainsKey(builtInResourceName))
            {
                temps.Add(builtInResourceName);
                context.AddBuildAssetInfo(new BuildAssetInfo()
                {
                    bundleName = builtInResourceName,
                    collectType = CollectType.DependCollect,
                });
            }

            if (parameters.WriteLinkXML)
            {
                temps.Add(AssetSettings.AssetsLinkXmlFile);
            }
            
            temps.Add("buildlogtep.json");
            ArrayUtility.AddRange(ref usedFiles, temps.ToArray());
            if (!context.buildParameters.force)
            {
                BuildHelper.RemoveBundleFiles(outputPath, usedFiles, false);
            }

            temps.Clear();
            temps.Add(AssetsManifest.AssetsManifestName);
            temps.Add(AssetsReporter.AssetsReporterFile);
            ArrayUtility.AddRange(ref usedFiles, temps.ToArray());
            BuildHelper.RemoveBundleFiles(context.buildOutputPath, usedFiles, false);
            ListPool<string>.Release(temps);
        }

        private static string AssetBundleNameWithVariant(string name, string variant)
        {
            return string.IsNullOrEmpty(variant) ? name : $"{name}.{variant}";
        }
        
        public static IList<UnityEditor.Build.Pipeline.Interfaces.IBuildTask> CreateTasks(string builtInShaderBundleName, string builtInResourceBundleName)
        {
            var buildTasks = new List<UnityEditor.Build.Pipeline.Interfaces.IBuildTask>(21);
			
            // Setup
            //buildTasks.Add(new SwitchToBuildPlatform());
            buildTasks.Add(new RebuildSpriteAtlasCache());

            // Player Scripts
            buildTasks.Add(new BuildPlayerScripts());
            buildTasks.Add(new PostScriptsCallback());

            // Dependency
            buildTasks.Add(new CalculateSceneDependencyData());
#if UNITY_2019_3_OR_NEWER
            buildTasks.Add(new CalculateCustomDependencyData());
#endif
            buildTasks.Add(new CalculateAssetDependencyData());
            buildTasks.Add(new StripUnusedSpriteSources());
            buildTasks.Add(new CreateBuiltInShadersBundle(builtInShaderBundleName));
            buildTasks.Add(new CreateBuiltInResourcesBundle(builtInResourceBundleName));
            buildTasks.Add(new PostDependencyCallback());

            // Packing
            buildTasks.Add(new GenerateBundlePacking());
            buildTasks.Add(new UpdateBundleObjectLayout());
            buildTasks.Add(new GenerateBundleCommands());
            buildTasks.Add(new GenerateSubAssetPathMaps());
            buildTasks.Add(new GenerateBundleMaps());
            buildTasks.Add(new PostPackingCallback());

            // Writing
            buildTasks.Add(new WriteSerializedFiles());
            buildTasks.Add(new ArchiveAndCompressBundles());
            buildTasks.Add(new AppendBundleHash());
            buildTasks.Add(new GenerateLinkXml());
            buildTasks.Add(new PostWritingCallback());

            return buildTasks;
        }
    }
}