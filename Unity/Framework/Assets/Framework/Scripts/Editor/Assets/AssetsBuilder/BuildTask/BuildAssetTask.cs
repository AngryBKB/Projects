using System;
using System.IO;
using Framework.Core;
using UnityEditor;

namespace Framework.Editor
{
    public class BuildAssetTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            var builds = context.GetPipelineBuilds();

            var outputPath = context.buildPipelinePath;
            Directory.CreateDirectory(outputPath);

            var manifest = UnityEditor.BuildPipeline.BuildAssetBundles(outputPath, builds, context.assetSettings.assetBundleOptions, context.buildParameters.buildTarget);
            if (manifest == null)
            {
                throw new Exception("Unity build error");
            }

            context.SetUnityManifest(manifest);
            
            //remove unused asset bundle
            var usedFiles = Array.ConvertAll(builds, build => AssetBundleNameWithVariant(build.assetBundleName, build.assetBundleVariant));
            BuildHelper.RemoveBunldeFiles(outputPath, usedFiles);
            
            ArrayUtility.Add(ref usedFiles, AssetsManifest.AssetsManifestName);
            BuildHelper.RemoveBunldeFiles(context.buildOutputPath, usedFiles);
        }

        private static string AssetBundleNameWithVariant(string name, string variant)
        {
            return string.IsNullOrEmpty(variant) ? name : $"{name}.{variant}";
        }
    }
}