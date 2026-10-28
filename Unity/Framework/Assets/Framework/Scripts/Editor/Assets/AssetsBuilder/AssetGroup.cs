using System;
using System.IO;
using Framework.Core;
using Framework.Logger;
using Framework.Pool;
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
        public string[] filters = Array.Empty<string>();
        public Object[] entries;

        public const string DefaultCustomName = "custom_name";
        private static readonly string[] cache = new string[1];

        public void CollectAssets(BuildContext context)
        {
            if (!enable)
            {
                return;
            }

            var count = entries.Length;
            if (count == 0)
            {
                return;
            }
            
            var filter = GetFilter();
            for (var i = 0; i < count; i++)
            {
                var entry = entries[i];
                if (entry == null)
                {
                    Log.ErrorFormat("entry is empty: {0} {1}", name, i);
                    continue;
                }
                
                var entryPath = AssetDatabase.GetAssetPath(entry);
                if (AssetDatabase.IsValidFolder(entryPath))
                {
                    cache[0] = entryPath;
                    var allGuids = AssetDatabase.FindAssets(filter, cache);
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
                        bundleName = name + context.assetSettings.GetGroupAssetSuffix();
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
                        bundleName = entryPath + context.assetSettings.GetEntryAssetSuffix();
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
                        bundleName = GetCustomName();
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

        private string GetFilter()
        {
            using var builder = StringBuilderEx.Get();
            var count = filters.Length;
            for (var i = 0; i < count; i++)
            {
                if (i == 0)
                {
                    builder.Append(filters[i]);
                }
                else
                {
                    builder.AppendFormat(" {0}", filters[i]);
                }
            }
            
            return builder.ToString();
        }
        
        private string GetCustomName()
        {
            if (!string.IsNullOrWhiteSpace(customName) && customName.Length > 0)
            {
                return customName;
            }
            
            return DefaultCustomName;
        }
    }
}