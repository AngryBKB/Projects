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
            setting = AssetDatabase.LoadAssetAtPath<AssetLabelSetting>(PathUtility.AssetLabelSettingFile);
            builds.Clear();
        }
        
        public static Dictionary<string, AssetBundleBuild> GetAssetBundleBuilds()
        {
            GetAssetBundleBuilds(setting.RootPath);
            return builds;
        }

        private static void GetAssetBundleBuilds(string path, LabelType parentLabel = LabelType.File, string parentAssetBundleName = "")
        {
            var entries = Directory.GetFileSystemEntries(path).Select(entry => entry.AltDirStyle());
            foreach (var entry in entries)
            {
                if (!AssetBuildsFilter.Valid(entry))
                {
                    continue;
                }
                
                var curLabel = setting.GetLabel(entry, parentLabel);
                if (curLabel <= LabelType.Editor)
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
                    BuildFile(entry, parentAssetBundleName);
                    continue;
                }

                LabelType childLabel = curLabel;
                string childAssetBundleName = "";

                switch (curLabel)
                {
                    case LabelType.None:
                    case LabelType.Editor:
                        throw new NotSupportedException();
                    case LabelType.File:
                        break;
                    case LabelType.Scene:
                        childAssetBundleName = PathUtility.GetAssetBundleName(entry + PathUtility.SceneData, false);
                        break;
                    case LabelType.EachScene:
                        childLabel = LabelType.Scene;
                        break;
                    case LabelType.Directory:
                        childAssetBundleName = PathUtility.GetAssetBundleName(entry, false);
                        break;
                    case LabelType.EachDirectory:
                        childAssetBundleName = PathUtility.GetAssetBundleName(entry, false);
                        childLabel = LabelType.Directory;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
                
//                string newLabel = "", newAssetBundleName = "";
//                if (labels.Contains(PathUtility.BuildFile))
//                {
//                    newLabel = PathUtility.BuildFile;
//                }
//                else if (label == PathUtility.BuildEachDirectory || labels.Contains(PathUtility.BuildEachDirectory))
//                {
//                    newAssetBundleName = PathUtility.GetAssetBundleName(entry, false);
//                    newLabel = PathUtility.BuildDirectory;
//                }
//                else if (label == PathUtility.BuildDirectory || labels.Contains(PathUtility.BuildDirectory))
//                {
//                    newAssetBundleName = PathUtility.GetAssetBundleName(entry, false);
//                }
//                else if (label == PathUtility.BuildScene)
//                {
//                    newAssetBundleName = PathUtility.GetAssetBundleName(entry + PathUtility.SceneData, false);
//                }
//                else if (labels.Contains(PathUtility.BuildEachScene))
//                {
//                    newLabel = PathUtility.BuildScene;
//                }

                GetAssetBundleBuilds(entry, childLabel, childAssetBundleName);
            }
        }

        private static string GetAssetBundleName(string path, LabelType label)
        {
            var assetBundleName = "";
            switch (label)
            {
                case LabelType.None:
                case LabelType.Editor:
                    break;
                case LabelType.File:
                    assetBundleName = PathUtility.GetAssetBundleName(path);
                    break;
                case LabelType.Scene:
                    break;
                case LabelType.EachScene:
                    break;
                case LabelType.Directory:
                case LabelType.EachDirectory:
                    assetBundleName = PathUtility.GetAssetBundleName(path, false);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            return assetBundleName;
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