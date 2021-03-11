using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Framework.Core;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    [Serializable]
    public class AssetLabel
    {
        public string path;
        public LabelType label;
    }
    
    //[CreateAssetMenu(menuName = "Settings/Asset Label")]
    public class AssetLabelSetting : ScriptableObject
    {
        public string RootPath = PathUtility.EditorResourcePath;
        public List<AssetLabel> Settings = new List<AssetLabel>();

        public LabelType GetLabel(string path, LabelType defaultType)
        {
            AssetLabel assetLabel = null;
            foreach (var setting in Settings)
            {
                if (path.StartsWith(setting.path))
                {
                    if (assetLabel == null || setting.path.Length > assetLabel.path.Length)
                    {
                        assetLabel = setting;
                    }
                }
            }

            return assetLabel?.label ?? defaultType;
        }

        [MenuItem("Assets/AssetLabel/None")]
        private static void MarkAsNone()
        {
            MarkAs(LabelType.None);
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
                AssetDatabase.CreateAsset(labelSetting, PathUtility.AssetLabelSettingFile);
            }

            foreach (var path in paths)
            {
                var asset = AssetDatabase.LoadMainAssetAtPath(path);
                if (asset != null)
                {
                    if (label == LabelType.None)
                    {
                        AssetDatabase.ClearLabels(asset);
                    }
                    else
                    {
                        AssetDatabase.SetLabels(asset, new []{label.ToString()});
                    }
                }
                
                AssetLabel assetLabel = null;
                foreach (var setting in labelSetting.Settings)
                {
                    if (setting.path == path)
                    {
                        assetLabel = setting;
                        break;
                    }
                }

                if (label == LabelType.None)
                {
                    labelSetting.Settings.Remove(assetLabel);
                }
                else
                {
                    if (assetLabel == null)
                    {
                        assetLabel = new AssetLabel {path = path};
                        labelSetting.Settings.Add(assetLabel);
                    }
                    
                    assetLabel.label = label;
                }
            }
            
            EditorUtility.SetDirty(labelSetting);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}