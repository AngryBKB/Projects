using System;
using System.IO;
using System.Linq;
using Framework.Core;
using UnityEditor;
using System.Collections.Generic;

namespace Framework.Editor
{
    public class AssetBuildsHelper
    {
        private static AssetLabelSetting setting;
        private static readonly Dictionary<string, AssetBundleBuild> builds = new Dictionary<string, AssetBundleBuild>();
        
        public static void Init()
        {
            var labelSetting = AssetDatabase.LoadAssetAtPath<AssetLabelSetting>(PathUtility.AssetLabelSettingFile);
            setting = labelSetting.Process();
            builds.Clear();
        }
        
        public static Dictionary<string, AssetBundleBuild> GetAssetBundleBuilds()
        {
            GetAssetBundleBuilds(setting.rootPath);
            return builds;
        }

        private static void GetAssetBundleBuilds(string path, string assetBundleName = "")
        {
            var entries = Directory.GetFileSystemEntries(path).Select(entry => entry.AltDirStyle());
            foreach (var entry in entries)
            {
                if (!AssetBuildsFilter.Valid(entry))
                {
                    continue;
                }

                if (setting.GetLabel(entry, out var curLabel) && curLabel == LabelType.Editor)
                {
                    continue;
                }

                var obj = AssetDatabase.LoadMainAssetAtPath(entry);
                if (!AssetBuildsFilter.Valid(obj))
                {
                    continue;
                }

                if (File.Exists(entry))
                {
                    BuildFile(entry, assetBundleName);
                    continue;
                }

                var childAssetBundleName = assetBundleName;
                if (curLabel == LabelType.File)
                {
                    childAssetBundleName = "";
                }
                else if (curLabel == LabelType.Scene)
                {
                    childAssetBundleName = PathUtility.GetAssetBundleName(entry + PathUtility.SceneData, false);
                }
                else if (curLabel == LabelType.Directory)
                {
                    childAssetBundleName = PathUtility.GetAssetBundleName(entry, false);
                }

                GetAssetBundleBuilds(entry, childAssetBundleName);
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