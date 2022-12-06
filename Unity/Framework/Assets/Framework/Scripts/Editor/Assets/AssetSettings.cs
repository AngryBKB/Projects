using System;
using System.Collections.Generic;
using System.IO;
using Framework.Core;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Editor
{
    [CreateAssetMenu(menuName = "Assets/Settings", fileName = nameof(AssetSettings))]
    public class AssetSettings : ScriptableObject
    {
        public string version;
        public Object rootEntry;
        public bool packByFileForAllSceneData = true;
        public string sceneDataSuffix = DefaultSceneDataSuffix;
        public string assetBundleVariant;
        public BuildAssetBundleOptions assetBundleOptions = BuildAssetBundleOptions.ChunkBasedCompression;
        public string buildPath = "BuildCaches/Assets/[Framework.Core.PlatformService.buildPlatform]";
        public string updatesPath = "BuildCaches/Assets/[Framework.Core.PlatformService.buildPlatform] Updates";
        public string downloadUrl = "http://127.0.0.1:1234/[Framework.Core.PlatformService.buildPlatform] Updates";
        public string loadPath = "{UnityEngine.Application.streamingAssetsPath}/[Framework.Core.PlatformService.buildPlatform]";
        public string downloadPath = "{UnityEngine.Application.persistentDataPath}/[Framework.Core.PlatformService.buildPlatform] Updates";

        public string[] extensionFilter =
        {
            ".cs",
            ".dll",
        };

        public string[] typeFilter =
        {
            "UnityEditor.LightingDataAsset",
            "UnityEngine.U2D.SpriteAtlas"
        };

        public AssetGroup[] groups;

        public const string DefaultSceneDataSuffix = "_scenedata";
        public const string DefaultAssetSettingsFile = "Assets/AssetSettings/AssetSettings.asset";
        public const string AssetLogFile = "Assets/Logs/AssetLogs.txt";
        public const string EditorWebPath = "../../Web/Server/Framework";
        public const string EditorWebUpdatesPath = EditorWebPath + "/{Framework.Core.PlatformService.buildPlatform} Updates";
        
        public static AssetSettings GetDefault()
        {
            var settings = AssetDatabase.LoadAssetAtPath<AssetSettings>(DefaultAssetSettingsFile);
            if (settings == null)
            {
                
            }
            
            if (settings.rootEntry != null)
            {
                settings.rootPath = AssetDatabase.GetAssetPath(settings.rootEntry);
                if (Directory.Exists(settings.rootPath))
                {
                    settings.rootPath += Path.AltDirectorySeparatorChar;
                }
            }

            StringEvaluator.ClearCache();
            return settings;
        }

        [NonSerialized]
        public string rootPath;
        
        public string evaluatedBuildPath
        {
            get
            {
                return StringEvaluator.Evaluate(buildPath, '[', ']', true);
            }
        }
        
        public string evaluatedUpdatesPath
        {
            get
            {
                return StringEvaluator.Evaluate(updatesPath, '[', ']', true);
            }
        }

        public string evaluatedDownloadUrl
        {
            get
            {
                return StringEvaluator.Evaluate(downloadUrl, '[', ']', true);
            }
        }
        
        public string evaluatedLoadPath
        {
            get
            {
                return StringEvaluator.Evaluate(loadPath, '[', ']', true);
            }
        }
        
        public string evaluatedDownlaodPath
        {
            get
            {
                return StringEvaluator.Evaluate(downloadPath, '[', ']', true);
            }
        }

        // public void InitPathEvaluate()
        // {
        //     buildPath = StringEvaluator.Evaluate(buildPath, '[', ']');
        //     downloadUrl = StringEvaluator.Evaluate(downloadUrl, '[', ']');
        //     loadPath = StringEvaluator.Evaluate(loadPath, '[', ']');
        //     downloadPath = StringEvaluator.Evaluate(downloadPath, '[', ']');
        // }

        private List<string> editorAssets;

        public void InitEditorGroup()
        {
            editorAssets = new List<string>(64);
            foreach (var group in groups)
            {
                if (group == null || group.packMode != AssetPackMode.Editor)
                {
                    continue;
                }
                
                foreach (var entry in group.entries)
                {
                    if (entry == null)
                    {
                        continue;
                    }

                    var path = AssetDatabase.GetAssetPath(entry);
                    if (Directory.Exists(path))
                    {
                        path += Path.AltDirectorySeparatorChar;
                    }

                    editorAssets.Add(path);
                }
            }
        }

        public bool IsValidAsset(string assetPath)
        {
            var extension = Path.GetExtension(assetPath);
            var isValid = !Array.Exists(extensionFilter, filter => filter == extension);

            if (!isValid)
            {
                return false;
            }
            
            foreach (var asset in editorAssets)
            {
                if (assetPath.Length == asset.Length)
                {
                    isValid = asset == assetPath;
                }
                else if (assetPath.Length > asset.Length)
                {
                    isValid = asset[asset.Length - 1] == Path.AltDirectorySeparatorChar && !assetPath.StartsWith(asset);
                }

                if (!isValid)
                {
                    return false;
                }
            }

            return true;
        }

        public bool IsValidAsset(Type assetType)
        {
            var fullName = assetType.FullName;
            return !Array.Exists(typeFilter, filter => filter == fullName);
        }
        
        public void Dispose()
        {
            rootPath = "";
            editorAssets = null;
        }
    }
}