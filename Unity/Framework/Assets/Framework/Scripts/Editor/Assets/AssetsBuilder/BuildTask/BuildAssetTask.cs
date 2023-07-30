using System;
using System.IO;
using System.Linq;
using System.Text;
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

            if (context.buildParameters.force)
            {
                IOUtility.ClearDirectory(outputPath);
            }
            
            var manifest = BuildPipeline.BuildAssetBundles(outputPath, builds, context.assetSettings.assetBundleOptions, context.buildParameters.buildTarget);
            if (manifest == null)
            {
                throw new Exception("Unity build error");
            }

            context.SetUnityManifest(manifest);
            
            //remove unused asset bundle
            var usedFiles = Array.ConvertAll(builds, build => AssetBundleNameWithVariant(build.assetBundleName, build.assetBundleVariant));
            IOUtility.RemoveUnusedFiles(outputPath, usedFiles);
            
            ArrayUtility.Add(ref usedFiles, AssetsManifest.AssetsManifestName);
            IOUtility.RemoveUnusedFiles(context.buildOutputPath, usedFiles);
            
            //write build log
            WriteAssetsBuildLog(context, builds);
        }
        
        private static void WriteAssetsBuildLog(BuildContext context, AssetBundleBuild[] builds)
        {
            var builder = new StringBuilder(1024);
            builder.AppendLine("AssetBundleName\tAssets");
            var length = context.rootEntryPath.Length;
            foreach (var build in builds)
            {
                var line = AssetBundleNameWithVariant(build.assetBundleName, build.assetBundleVariant) + "\t";
                line = build.assetNames.Aggregate(line, (cur, nxt) => $"{cur}{nxt.Substring(length)}+").TrimEnd('+');
                builder.AppendLine(line);
            }

            IOUtility.WriteAllText(context.assetLogFile, builder.ToString());
        }
        
        private static string AssetBundleNameWithVariant(string name, string variant)
        {
            return string.IsNullOrEmpty(variant) ? name : $"{name}.{variant}";
        }
    }
}