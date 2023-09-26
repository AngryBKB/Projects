using System;
using System.Linq;
using System.Text;

namespace Framework.Editor
{
    public class VerifyBuildTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            var createBundles = context.unityManifest.GetAllAssetBundles();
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
                var builder = new StringBuilder(128);
                foreach (var difference in differences)
                {
                    builder.Append(difference);
                    builder.Append(' ');
                }
                
                throw new Exception(string.Format(tip, builder));
            }
        }
    }
}