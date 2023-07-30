using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Editor
{
    [CreateAssetMenu(menuName = "Assets/Group", fileName = nameof(AssetGroup))]
    public class AssetGroup : ScriptableObject
    {
        public AssetPackMethod packMethod = AssetPackMethod.Group;
        public char replaceExtensionSeparatorCharWith = '_';
        public string filter = "";
        public Object[] entries;

        public void CollectAssets(BuildContext context)
        {
            foreach (var entry in entries)
            {
                if (entry == null)
                {
                    continue;
                }
                
                var entryPath = AssetDatabase.GetAssetPath(entry);
                if (AssetDatabase.IsValidFolder(entryPath))
                {
                    var allGuids = AssetDatabase.FindAssets(filter, new[] { entryPath });
                    foreach (var guid in allGuids)
                    {
                        var assetPath = AssetDatabase.GUIDToAssetPath(guid);
                        PackAsset(context, assetPath, entryPath);
                    }
                }
                else
                {
                    PackAsset(context, entryPath, entryPath);
                }
            }
        }
        
        protected virtual void PackAsset(BuildContext context, string assetPath, string entryPath)
        {
            if (!context.IsValidAsset(assetPath))
            {
                return;
            }

            var assetType = AssetDatabase.GetMainAssetTypeAtPath(assetPath);
            if (!context.IsValidAsset(assetType))
            {
                return;
            }

            var info = new CollectAssetInfo
            {
                assetPath = assetPath,
                assetType = assetType,
                entryPath = entryPath,
                isEditor = packMethod == AssetPackMethod.Editor
            };

            if (!info.isEditor)
            {
                string bundleName;
                switch (packMethod)
                {
                    case AssetPackMethod.Group:
                    {
                        bundleName = name;
                    }
                        break;
                    case AssetPackMethod.File:
                    {
                        bundleName = assetPath;
                    }
                        break;
                    case AssetPackMethod.Folder:
                    {
                        var pos = assetPath.LastIndexOf(Path.AltDirectorySeparatorChar);
                        bundleName = pos != -1 ? assetPath.Substring(0, pos) : assetPath;
                    }

                        break;
                    case AssetPackMethod.Entry:
                    {
                        bundleName = entryPath;
                    }
                        break;
                    case AssetPackMethod.TopSubEntry:
                    {
                        var pos = assetPath.IndexOf('/', entryPath.Length + 1);
                        bundleName = pos != -1 ? assetPath.Substring(0, pos) : entryPath;
                    }

                        break;
                    case AssetPackMethod.Editor:
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                if (replaceExtensionSeparatorCharWith != '.' && Path.HasExtension(bundleName))
                {
                    var extension = Path.GetExtension(bundleName);
                    var replaceExtension = extension.Replace('.', replaceExtensionSeparatorCharWith);
                    bundleName = bundleName.Substring(0, bundleName.Length - extension.Length) + replaceExtension;
                }

                info.bundleName = bundleName;
                info.dependAssets = context.GetDependAssets(assetPath);
            }

            context.AddCollectAssetInfo(info);
        }
    }
}