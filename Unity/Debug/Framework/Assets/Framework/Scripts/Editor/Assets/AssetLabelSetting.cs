using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Framework.Core;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;

namespace Framework.Editor
{
    [Serializable]
    public class AssetLabel
    {
        public string path;
        public LabelType label;
    }
  
    public class AssetLabelSetting : ScriptableObject
    {
        public string rootPath = PathUtility.EditorResourcePath;
        public List<AssetLabel> settings = new List<AssetLabel>();

        public bool GetLabel(string path, out LabelType type)
        {
            var assetLabel = settings.FirstOrDefault(setting => setting.path == path);
            if (assetLabel == null)
            {
                type = 0;
                return false;
            }

            type = assetLabel.label;
            return true;
        }

        public AssetLabelSetting Process()
        {
            var labelSetting = CreateInstance<AssetLabelSetting>();
            foreach (var setting in settings)
            {
                if (setting.label == LabelType.EachScene)
                {
                    var directories = Directory.GetDirectories(setting.path).Select(directory => directory.AltDirStyle());
                    foreach (var directory in directories)
                    {
                        var asset = AssetDatabase.LoadMainAssetAtPath(directory);
                        if (asset == null)
                        {
                            continue;
                        }

                        var assetLabel = new AssetLabel {path = directory, label = LabelType.Scene};
                        labelSetting.settings.Add(assetLabel);
                    }
                }
                else if (setting.label == LabelType.EachDirectory)
                {
                    var directories = Directory.GetDirectories(setting.path).Select(directory => directory.AltDirStyle());;
                    foreach (var directory in directories)
                    {
                        var asset = AssetDatabase.LoadMainAssetAtPath(directory);
                        if (asset == null)
                        {
                            continue;
                        }

                        var assetLabel = new AssetLabel {path = directory, label = LabelType.Directory};
                        labelSetting.settings.Add(assetLabel);
                    }
                }
                else
                {
                    labelSetting.settings.Add(setting);
                }
            }

            return labelSetting;
        }

        [MenuItem("Assets/AssetLabel/Clear Select")]
        private static void ClearSelect()
        {
            var paths = Selection.assetGUIDs.Select(AssetDatabase.GUIDToAssetPath);
            var labelSetting = AssetDatabase.LoadAssetAtPath<AssetLabelSetting>(PathUtility.AssetLabelSettingFile);
            if (labelSetting == null)
            {
                return;
            }
            
            foreach (var path in paths)
            {
                Clear(path, labelSetting);
            }
            
            EditorUtility.SetDirty(labelSetting);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
        
        [MenuItem("Assets/AssetLabel/Clear Recursive")]
        private static void ClearRecursive()
        {
            var paths = Selection.assetGUIDs.Select(AssetDatabase.GUIDToAssetPath);
            var labelSetting = AssetDatabase.LoadAssetAtPath<AssetLabelSetting>(PathUtility.AssetLabelSettingFile);
            if (labelSetting == null)
            {
                return;
            }
            
            foreach (var path in paths)
            {
                var entries = Directory.GetFileSystemEntries(path, "*", SearchOption.AllDirectories).Select(entry => entry.AltDirStyle());
                foreach (var entry in entries)
                {
                    Clear(entry, labelSetting);
                }
            }
            
            EditorUtility.SetDirty(labelSetting);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void Clear(string path, AssetLabelSetting setting)
        {
            for (var i = 0; i < setting.settings.Count; i++)
            {
                if (setting.settings[i].path != path)
                {
                    continue;
                }
                    
                setting.settings.RemoveAt(i);
                break;
            }
        }

        [MenuItem("Assets/AssetLabel/Editor Only")]
        private static void MarkAsEditorOnly()
        {
            MarkAs(LabelType.Editor);
        }
        
        [MenuItem("Assets/AssetLabel/Build File")]
        private static void MarkAsBuildFile()
        {
            MarkAs(LabelType.File);
        }

        [MenuItem("Assets/AssetLabel/Build Scene")]
        private static void MarkAsBuildScene()
        {
            MarkAs(LabelType.Scene);
        }
        
        [MenuItem("Assets/AssetLabel/Build Each Scene")]
        private static void MarkAsBuildEachScene()
        {
            MarkAs(LabelType.EachScene);
        }
        
        [MenuItem("Assets/AssetLabel/Build Directory")]
        private static void MarkAsBuildDirectory()
        {
            MarkAs(LabelType.Directory);
        }
        
        [MenuItem("Assets/AssetLabel/Build Each Directory")]
        private static void MarkAsBuildEachDirectory()
        {
            MarkAs(LabelType.EachDirectory);
        }
        

        private static void MarkAs(LabelType label)
        {
            var paths = Selection.assetGUIDs.Select(AssetDatabase.GUIDToAssetPath);
            var labelSetting = AssetDatabase.LoadAssetAtPath<AssetLabelSetting>(PathUtility.AssetLabelSettingFile);
            if (labelSetting == null)
            {
                labelSetting = CreateInstance<AssetLabelSetting>();
                IOUtility.MakeSureParentDirectory(PathUtility.AssetLabelSettingFile);
                AssetDatabase.CreateAsset(labelSetting, PathUtility.AssetLabelSettingFile);
            }

            foreach (var path in paths)
            {
                var assetLabel = labelSetting.settings.FirstOrDefault(setting => setting.path == path);
                if (assetLabel == null)
                {
                    assetLabel = new AssetLabel {path = path};
                    labelSetting.settings.Add(assetLabel);
                }
                
                assetLabel.label = label;
            }
            
            EditorUtility.SetDirty(labelSetting);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}