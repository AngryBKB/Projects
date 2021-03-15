using System;
using System.IO;
using Framework.Core;
using UnityEditor;
using System.Collections.Generic;

namespace Framework.Editor
{
    public class AssetBundleBuildsHelper
    {
        private static AssetBundleSetting setting;
        private static readonly Dictionary<string, AssetBundleBuild> builds = new Dictionary<string, AssetBundleBuild>();
        
        public static Dictionary<string, AssetBundleBuild> GetAssetBundleBuilds()
        {
            builds.Clear();
            setting = AssetBundleSetting.GetProcessSetting(PathUtility.AssetBundleSettingFile);
            GetAssetBundleBuilds(PathUtility.EditorResourcePath);
            return builds;
        }

        private static void GetAssetBundleBuilds(string path, string assetBundleName = "")
        {
            var entries = IOUtility.GetFileSystemEntries(path);
            foreach (var entry in entries)
            {
                if (!AssetBundleFilter.Valid(entry))
                {
                    continue;
                }

                if (setting.GetLabel(entry, out var label) && label == LabelType.Editor)
                {
                    continue;
                }

                var obj = AssetDatabase.LoadMainAssetAtPath(entry);
                if (!AssetBundleFilter.Valid(obj))
                {
                    continue;
                }

                string nowAssetBundleName;
                switch (label)
                {
                    case LabelType.Editor:
                    case LabelType.EachScene:
                    case LabelType.EachDirectory:
                        throw new NotSupportedException();
                    case LabelType.File:
                        nowAssetBundleName = "";
                        break;
                    case LabelType.Scene:
                        nowAssetBundleName = PathUtility.GetAssetBundleName(entry);
                        break;
                    case LabelType.SceneData:
                        nowAssetBundleName = PathUtility.GetAssetBundleName(entry + PathUtility.SceneData, false);
                        break;
                    case LabelType.Directory:
                        nowAssetBundleName = PathUtility.GetAssetBundleName(entry, false);
                        break;
                    default:
                        nowAssetBundleName = assetBundleName;
                        break;
                }
                
                if (File.Exists(entry))
                {
                    BuildFile(entry, nowAssetBundleName);
                }
                else
                {
                    GetAssetBundleBuilds(entry, nowAssetBundleName);
                }
            }
        }

        private static void BuildFile(string path, string assetBundleName)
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