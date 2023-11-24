using System;
using System.Linq;
using System.Text;
using Framework.Core;

namespace Framework.Editor
{
    public class VerifyBuildTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            string[] createBundles;
            switch (context.assetSettings.buildPipeline)
            {
                case BuildPipeline.Builtin:
                    createBundles = context.unityManifest.GetAllAssetBundles();
                    break;
                case BuildPipeline.Scriptable:
                    createBundles = context.unityResults.BundleInfos.Keys.ToArray();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            var bundles = context.buildBundleInfos.Keys;

            var differences = createBundles.Except(bundles).ToArray();
            CheckDifferences(differences, "there are differences in create bundles: {0}");

            differences = bundles.Except(createBundles).ToArray();
            CheckDifferences(differences, "there are differences in bundles: {0}");
        }

        private static void CheckDifferences(string[] differences, string tip)
        {
            if (differences.Length > 0)
            {
                var builder = StringUtility.GetSharedStringBuilder();
                foreach (var difference in differences)
                {
                    builder.Append(difference);
                    builder.Append(' ');
                }
                
                throw new Exception(StringUtility.Format(tip, builder.ToString()));
            }
        }
    }
}