using System;
using System.Linq;
using System.Text;

namespace Framework.Editor
{
    public class VerifyBuildTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            var unityCreateBundles = context.unityManifest.GetAllAssetBundles();
            var bundles = context.buildBundleInfos.Keys;

            var differences = unityCreateBundles.Except(bundles).ToArray();
            CheckDifferences(differences);

            differences = bundles.Except(unityCreateBundles).ToArray();
            CheckDifferences(differences);
        }

        private static void CheckDifferences(string[] differences)
        {
            if (differences.Length > 0)
            {
                var builder = new StringBuilder(128);
                foreach (var difference in differences)
                {
                    builder.Append(difference);
                    builder.Append(' ');
                }
                
                throw new Exception($"there are differences in bundles: {builder}");
            }
        }
    }
}