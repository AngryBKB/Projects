using System.IO;
using System.Linq;
using Framework.Core;
using UnityEditor;
using System.Collections.Generic;

namespace Framework.Editor
{
    public class AssetBuildsHelper
    {
        public static Dictionary<string, AssetBundleBuild> GetAssetBundleBuilds(string path)
        {
            var builds = new Dictionary<string, AssetBundleBuild>();
            GetAssetBundleBuilds(path, ref builds);
            return builds;
        }

        private static void GetAssetBundleBuilds(string path, ref Dictionary<string, AssetBundleBuild> builds,
            string label = "", string assetBundleName = "")
        {
            var entries = Directory.GetFileSystemEntries(path).Select(entry => entry.AltDirStyle());
            foreach (var entry in entries)
            {
                if (!AssetBuildsFilter.Valid(entry))
                {
                    continue;
                }

                var obj = AssetDatabase.LoadMainAssetAtPath(entry);
                if (!AssetBuildsFilter.Valid(obj))
                {
                    continue;
                }

                var labels = AssetDatabase.GetLabels(obj);
                if (labels.Contains(PathUtility.EditorOnly))
                {
                    continue;
                }

                if (File.Exists(entry))
                {
                    BuildFile(entry, ref builds, assetBundleName);
                    continue;
                }

                string newLabel = "", newAssetBundleName = "";
                if (labels.Contains(PathUtility.BuildFile))
                {
                    newLabel = PathUtility.BuildFile;
                }
                else if (label == PathUtility.BuildEachDirectory || labels.Contains(PathUtility.BuildEachDirectory))
                {
                    newAssetBundleName = PathUtility.GetAssetBundleName(entry, false);
                    newLabel = PathUtility.BuildDirectory;
                }
                else if (label == PathUtility.BuildDirectory || labels.Contains(PathUtility.BuildDirectory))
                {
                    newAssetBundleName = PathUtility.GetAssetBundleName(entry, false);
                }
                else if (label == PathUtility.BuildScene)
                {
                    newAssetBundleName = PathUtility.GetAssetBundleName(entry + PathUtility.SceneData, false);
                }
                else if (labels.Contains(PathUtility.BuildEachScene))
                {
                    newLabel = PathUtility.BuildScene;
                }

                GetAssetBundleBuilds(entry, ref builds, newLabel, newAssetBundleName);
            }
        }

        private static void BuildFile(string path, ref Dictionary<string, AssetBundleBuild> builds,
            string assetBundleName)
        {
            if (string.IsNullOrEmpty(assetBundleName))
            {
                assetBundleName = PathUtility.GetAssetBundleName(path);
            }

            if (builds.TryGetValue(assetBundleName, out var build))
            {
                ArrayUtility.Add(ref build.assetNames, path);
            }
            else
            {
                build = new AssetBundleBuild
                {
                    assetBundleName = assetBundleName,
                    assetNames = new[] {path},
                    assetBundleVariant = PathUtility.AssetBundleVariant
                };
            }

            builds[assetBundleName] = build;
        }
    }
}