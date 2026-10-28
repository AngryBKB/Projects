using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Core;
using Framework.Pool;

namespace Framework.Editor
{
    public class VerifyBuildTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            IEnumerable<string> createBundles;
            switch (context.assetSettings.buildPipeline)
            {
                case BuildPipeline.Builtin:
                    createBundles = context.unityManifest.GetAllAssetBundles();
                    break;
                case BuildPipeline.Scriptable:
                    createBundles = context.unityResults.BundleInfos.Keys;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            var bundles = context.buildBundleInfos.Keys;

            var differences = createBundles.Except(bundles);
            CheckDifferences(differences, "there are differences in create bundles: {0}");

            differences = bundles.Except(createBundles);
            CheckDifferences(differences, "there are differences in bundles: {0}");
        }

        private static void CheckDifferences(IEnumerable<string> differences, string tip)
        {
            var enumerable = differences as string[] ?? differences.ToArray();
            if (enumerable != null && enumerable.Length > 0)
            {
                using var builder = StringBuilderEx.Get();
                foreach (var difference in enumerable)
                {
                    builder.Append(difference);
                    builder.Append(' ');
                }
                
                throw new Exception(StringUtility.Format(tip, builder));
            }
        }
    }
}