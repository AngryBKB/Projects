using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Framework.Core;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
using SceneAsset = UnityEditor.SceneAsset;

namespace Framework.Editor
{
    [CreateAssetMenu(menuName = "Assets/Group", fileName = nameof(AssetGroup))]
    public class AssetGroup : ScriptableObject
    {
        public AssetPackMode packMode;
        public AssetBundleNamingMode bundleNamingMode;
        public bool bundleNamingRemoveRootEntryPath = true;
        public char replaceExtensionSeparatorCharWith = '_';
        public Object[] entries;

        protected AssetSettings settings;
        protected Dictionary<string, AssetBuildInfo> infos;

        public virtual void PackAssets(AssetSettings inSettings, Dictionary<string, AssetBuildInfo> inInfos)
        {
            if (packMode == AssetPackMode.Editor)
            {
                return;
            }
            
            settings = inSettings;
            infos = inInfos;
            
            foreach (var entry in entries)
            {
                if (entry == null)
                {
                    continue;
                }
                
                var entryPath = AssetDatabase.GetAssetPath(entry);
                if (Directory.Exists(entryPath))
                {
                    var sceneGuids = AssetDatabase.FindAssets("t:scene", new[] { entryPath });
                    var allGuids = AssetDatabase.FindAssets("", new[] { entryPath }).ToList();
                    foreach (var sceneGuid in sceneGuids)
                    {
                        var scenePath = AssetDatabase.GUIDToAssetPath(sceneGuid);
                        var sceneDataPath = scenePath.Substring(0, scenePath.Length - Path.GetExtension(scenePath).Length);
                        var sceneDataGuids = AssetDatabase.FindAssets("", new[] { sceneDataPath });
                        
                        PackSceneAsset(scenePath, entryPath, sceneDataPath, sceneDataGuids);

                        foreach (var sceneDataGuid in sceneDataGuids)
                        {
                            allGuids.Remove(sceneDataGuid);
                        }

                        allGuids.Remove(sceneGuid);
                    }

                    foreach (var guid in allGuids)
                    {
                        var assetPath = AssetDatabase.GUIDToAssetPath(guid);
                        PackAsset(assetPath, entryPath);
                    }
                }
                else
                {
                    var asset = AssetDatabase.LoadMainAssetAtPath(entryPath);
                    if (asset is SceneAsset)
                    {
                        PackSceneAsset(entryPath, entryPath);
                    }
                    else
                    {
                        PackAsset(entryPath, entryPath);
                    }
                }
            }

            infos = null;
            settings = null;
        }

        protected virtual void PackSceneAsset(string scenePath, string entry, string sceneDataPath = "", string[] sceneDataGuids = null)
        {
            var info = new AssetBuildInfo { path = scenePath, entry = entry, bundleName = scenePath };
            AddAssetBuildInfo(info);

            if (string.IsNullOrEmpty(sceneDataPath))
            {
                sceneDataPath = scenePath.Substring(0, scenePath.Length - Path.GetExtension(scenePath).Length);
            }

            if (sceneDataGuids == null)
            {
                sceneDataGuids = AssetDatabase.FindAssets("", new[] { sceneDataPath });
            }

            foreach (var sceneDataGuid in sceneDataGuids)
            {
                var dataPath = AssetDatabase.GUIDToAssetPath(sceneDataGuid);
                if (settings.packByFileForAllSceneData)
                {
                    if (!IsValidAsset(dataPath))
                    {
                        continue;
                    }
                    
                    AddAssetBuildInfo(new AssetBuildInfo
                    {
                        path = dataPath,
                        bundleName = sceneDataPath + settings.sceneDataSuffix
                    });
                }
                else
                {
                    PackAsset(dataPath, entry);
                }
            }
        }

        protected virtual void PackAsset(string assetPath, string entry)
        {
            if (!IsValidAsset(assetPath))
            {
                return;
            }

            var info = new AssetBuildInfo { path = assetPath, entry = entry};
            switch (packMode)
            {
                case AssetPackMode.Group:
                    info.bundleName = name;
                    break;
                case AssetPackMode.File:
                    info.bundleName = assetPath;
                    break;
                case AssetPackMode.Folder:
                {
                    var pos = assetPath.LastIndexOf(Path.AltDirectorySeparatorChar);
                    info.bundleName = pos != -1 ? assetPath.Substring(0, pos) : assetPath;
                }

                    break;
                case AssetPackMode.Entry:
                    info.bundleName = entry;
                    break;
                case AssetPackMode.TopSubEntry:
                {
                    var pos = assetPath.IndexOf('/', entry.Length + 1);
                    info.bundleName = pos != -1 ? assetPath.Substring(0, pos) : entry;
                }

                    break;
                case AssetPackMode.Editor:
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            AddAssetBuildInfo(info);
        }

        protected void AddAssetBuildInfo(AssetBuildInfo info)
        {
            if (infos.ContainsKey(info.path))
            {
                if (infos[info.path].Compare(info))
                {
                    Debug.LogError($"already exist info {info.path}");
                    return;
                }

                infos.Remove(info.path);
            }

            if (bundleNamingRemoveRootEntryPath && !string.IsNullOrEmpty(settings.rootPath) && info.bundleName.StartsWith(settings.rootPath))
            {
                info.bundleName = info.bundleName.Substring(settings.rootPath.Length);
            }

            if (replaceExtensionSeparatorCharWith != '.' && Path.HasExtension(info.bundleName))
            {
                var extension = Path.GetExtension(info.bundleName);
                var replaceExtension = extension.Replace('.', replaceExtensionSeparatorCharWith);
                info.bundleName = info.bundleName.Replace(extension, replaceExtension);
            }

            switch (bundleNamingMode)
            {
                case AssetBundleNamingMode.BundleName:
                    info.bundleName = info.bundleName.ToLower();
                    break;
                case AssetBundleNamingMode.HashOfBundleName:
                    info.bundleName = HashUtility.MD5Value(info.bundleName);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            infos.Add(info.path, info);
        }

        private bool IsValidAsset(string assetPath)
        {
            if (!settings.IsValidAsset(assetPath))
            {
                return false;
            }

            var type = AssetDatabase.GetMainAssetTypeAtPath(assetPath);
            if (!settings.IsValidAsset(type))
            {
                return false;
            }

            return true;
        }
    }
}