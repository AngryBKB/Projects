using System;
using System.IO;
using Framework.Property;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Editor
{
    [CreateAssetMenu(menuName = "Framework/Assets/Group", fileName = nameof(AssetGroup), order = 3)]
    public class AssetGroup : ScriptableObject
    {
        public bool enable = true;
        public AssetPackMethod packMethod = AssetPackMethod.File;
        [ShowIf(field = nameof(packMethod), value = AssetPackMethod.CustomName)]
        public string customName = DefaultCustomName;
        [ShowIf(field = nameof(packMethod), value = AssetPackMethod.CustomMethod)]
        public CustomPackMethod customPackMethod;
        public string filter;
        public Object[] entries;

        public const string DefaultCustomName = "custom_name";

        public void CollectAssets(BuildContext context)
        {
            if (!enable)
            {
                return;
            }
            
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
                collectType = CollectType.MainCollect,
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
                        var pos = assetPath.LastIndexOf(Path.AltDirectorySeparatorChar, entryPath.Length);
                        if (pos != -1)
                        {
                            bundleName = assetPath.Substring(0, pos) + context.assetSettings.GetFolderAssetSuffix();
                        }
                        else
                        {
                            bundleName = assetPath;
                        }
                    }
                        break;
                    case AssetPackMethod.Entry:
                    {
                        bundleName = entryPath;
                    }
                        break;
                    case AssetPackMethod.TopSubFolder:
                    {
                        var pos = assetPath.IndexOf(Path.AltDirectorySeparatorChar, entryPath.Length + 1);
                        if (pos != -1)
                        {
                            bundleName = assetPath.Substring(0, pos) + context.assetSettings.GetFolderAssetSuffix();
                        }
                        else
                        {
                            bundleName = assetPath;
                        }
                    }
                        break;
                    case AssetPackMethod.CustomName:
                    {
                        bundleName = customName;
                    }
                        break;
                    case AssetPackMethod.CustomMethod:
                    {
                        if (customPackMethod == null)
                        {
                            throw new Exception($"{name} custom pack method is null");
                        }

                        bundleName = customPackMethod.Pack(context, assetPath, entryPath);
                    }
                        break;
                    case AssetPackMethod.Editor:
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                info.bundleName = bundleName;
                info.dependAssets = context.GetDependAssets(assetPath);
            }

            context.AddCollectAssetInfo(info);
        }
    }
}