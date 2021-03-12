using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Framework.Core;
using UnityEditor;
using UnityEngine;
using SceneAsset = UnityEditor.SceneAsset;

namespace Framework.Editor
{
    public class AssetBundleSetting : ScriptableObject
    {
        public string rootPath = PathUtility.EditorResourcePath;
        public List<AssetBundleSettingUnit> units = new List<AssetBundleSettingUnit>();

        public bool GetLabel(string path, out LabelType label)
        {
            var unit = units.FirstOrDefault(item => item.path == path);
            if (unit == null)
            {
                label = 0;
                return false;
            }

            label = unit.label;
            return true;
        }

        public static AssetBundleSetting GetProcessSetting(string path)
        {
            var processSetting = CreateInstance<AssetBundleSetting>();
            var setting = AssetDatabase.LoadAssetAtPath<AssetBundleSetting>(path);
            if (setting == null)
            {
                return processSetting;
            }
            
            var paths = setting.units.Select(unit => unit.path).ToList();
            foreach (var unit in setting.units)
            {
                switch (unit.label)
                {
                    case LabelType.Editor:
                    case LabelType.File:
                    case LabelType.SceneData:
                    case LabelType.Directory:
                        processSetting.units.Add(unit);
                        break;
                    case LabelType.Scene:
                    {
                        var asset = AssetDatabase.LoadMainAssetAtPath(unit.path);
                        if (!(asset is SceneAsset))
                        {
                            continue;
                        }

                        processSetting.units.Add(unit);

                        var directory = $"{Path.GetDirectoryName(unit.path)}/{Path.GetFileNameWithoutExtension(unit.path)}".AltDirStyle();
                        if (!paths.Contains(directory))
                        {
                            processSetting.units.Add(new AssetBundleSettingUnit(directory, LabelType.SceneData));
                        }
                    }
                        break;
                    case LabelType.EachScene:
                    {
                        var files = IOUtility.GetFileSystemEntries(unit.path, "*.unity", SearchOption.AllDirectories);
                        foreach (var file in files)
                        {
                            var asset = AssetDatabase.LoadMainAssetAtPath(file);
                            if (!(asset is SceneAsset))
                            {
                                continue;
                            }

                            if (!paths.Contains(file))
                            {
                                processSetting.units.Add(new AssetBundleSettingUnit(file, LabelType.Scene));
                            }

                            var directory = $"{Path.GetDirectoryName(file)}/{Path.GetFileNameWithoutExtension(file)}".AltDirStyle();
                            if (!paths.Contains(directory))
                            {
                                processSetting.units.Add(new AssetBundleSettingUnit(directory, LabelType.SceneData));
                            }
                        }
                    }
                        break;
                    case LabelType.EachDirectory:
                    {
                        var directories = IOUtility.GetDirectories(unit.path, predicate: directory => !paths.Contains(directory), selector: directory => directory.AltDirStyle());
                        foreach (var directory in directories)
                        {
                            processSetting.units.Add(new AssetBundleSettingUnit(directory, LabelType.Directory));
                        }
                    }
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
            
            return processSetting;
        }

        [MenuItem("Assets/Asset Bundle Setting/Clear(Select)", priority = 0)]
        private static void ClearSelect()
        {
            Clear(false);
        }
        
        [MenuItem("Assets/Asset Bundle Setting/Clear(Recursive)", priority = 1)]
        private static void ClearRecursive()
        {
            Clear(true);
        }

        [MenuItem("Assets/Asset Bundle Setting/Editor", priority = 100)]
        private static void MarkAsEditor()
        {
            MarkAs(LabelType.Editor);
        }
        
        [MenuItem("Assets/Asset Bundle Setting/File", priority = 101)]
        private static void MarkAsFile()
        {
            MarkAs(LabelType.File);
        }

        [MenuItem("Assets/Asset Bundle Setting/Scene", priority = 102)]
        private static void MarkAsScene()
        {
            MarkAs(LabelType.Scene);
        }
        
        [MenuItem("Assets/Asset Bundle Setting/Each Scene", priority = 103)]
        private static void MarkAsEachScene()
        {
            MarkAs(LabelType.EachScene);
        }
        
        [MenuItem("Assets/Asset Bundle Setting/Scene Data", priority = 104)]
        private static void MarkAsSceneData()
        {
            MarkAs(LabelType.SceneData);
        }
        
        [MenuItem("Assets/Asset Bundle Setting/Directory", priority = 105)]
        private static void MarkAsDirectory()
        {
            MarkAs(LabelType.Directory);
        }
        
        [MenuItem("Assets/Asset Bundle Setting/Each Directory", priority = 106)]
        private static void MarkAsEachDirectory()
        {
            MarkAs(LabelType.EachDirectory);
        }

        private static void Clear(bool recursive)
        {
            Do(labelSetting =>
            {
                var paths = Selection.assetGUIDs.Select(AssetDatabase.GUIDToAssetPath);
                foreach (var path in paths)
                {
                    if (recursive && Directory.Exists(path))
                    {
                        var entries = IOUtility.GetFileSystemEntries(path, searchOption: SearchOption.AllDirectories);
                        foreach (var entry in entries)
                        {
                            Clear(entry, labelSetting);
                        }
                    }

                    Clear(path, labelSetting);
                }
            });
        }

        private static void Clear(string path, AssetBundleSetting setting)
        {
            for (var i = 0; i < setting.units.Count; i++)
            {
                if (setting.units[i].path == path)
                {
                    setting.units.RemoveAt(i);
                    return;
                }
            }
        }
        
        private static void MarkAs(LabelType label)
        {
            Do(labelSetting =>
            {
                var paths = Selection.assetGUIDs.Select(AssetDatabase.GUIDToAssetPath);
                foreach (var path in paths)
                {
                    var assetLabel = labelSetting.units.FirstOrDefault(setting => setting.path == path);
                    if (assetLabel == null)
                    {
                        labelSetting.units.Add(new AssetBundleSettingUnit(path, label));
                    }
                    else
                    {
                        assetLabel.label = label;
                    }
                }
            });
        }
        
        private static void Do(Callback<AssetBundleSetting> callback)
        {
            var labelSetting = AssetDatabase.LoadAssetAtPath<AssetBundleSetting>(PathUtility.AssetBundleSettingFile);
            if (labelSetting == null)
            {
                labelSetting = CreateInstance<AssetBundleSetting>();
                IOUtility.MakeSureParentDirectory(PathUtility.AssetBundleSettingFile);
                AssetDatabase.CreateAsset(labelSetting, PathUtility.AssetBundleSettingFile);
            }

            callback(labelSetting);
            
            EditorUtility.SetDirty(labelSetting);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}