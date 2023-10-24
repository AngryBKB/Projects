using System;
using System.IO;
using Framework.Core;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Editor
{
    [CreateAssetMenu(menuName = "Assets/Settings", fileName = nameof(AssetSettings), order = 1)]
    public class AssetSettings : ScriptableObject
    {
        public string version;
        public Object rootEntry;
        public BuildPipeline buildPipeline = BuildPipeline.Builtin;
        public CompressMethod compressMethod = CompressMethod.LZ4;
        public BundleNamingMethod bundleNamingMethod = BundleNamingMethod.BundleName;
        public BundleEncryptionMethod encryptionMethod = BundleEncryptionMethod.None;
        public byte encryptionKey = 32;
        public char replaceExtensionSeparatorCharWith = '_';
        public bool bundleNamingRemoveRootEntryPath = true;
        public bool assetLoadNameRemoveRootEntryPath = true;
        public bool packByFileForAllSceneData = true;
        public string sceneDataSuffix = DefaultSceneDataSuffix;
        public string shareAssetSuffix = DefaultShareAssetSuffix;
        public string buildPath = "BuildCaches/Assets/[Framework.Core.PlatformService.buildPlatform]";
        public string updatesPath = "BuildCaches/Assets/[Framework.Core.PlatformService.buildPlatform] Updates";
        public string downloadUrl = "http://127.0.0.1:1234/[Framework.Core.PlatformService.buildPlatform] Updates";
        public string loadPath = "{UnityEngine.Application.streamingAssetsPath}/[Framework.Core.PlatformService.buildPlatform]";
        public string downloadPath = "{UnityEngine.Application.persistentDataPath}/[Framework.Core.PlatformService.buildPlatform] Updates";

        [NonSerialized]
        public string assetBundleVariant = "";
        
        public string[] extensionFilter =
        {
            ".cs",
            ".dll",
            ".so",
            ".meta"
        };

        public string[] typeFilter =
        {
            "UnityEditor.LightingDataAsset",
            "UnityEngine.U2D.SpriteAtlas"
        };

        public AssetGroup[] groups;

        public const string DefaultSceneDataSuffix = "_scenedata";
        public const string DefaultShareAssetSuffix = "_share";
        public const string DefaultAssetSettingsFile = "Assets/AssetSettings/" + nameof(AssetSettings) + ".asset";
        public const string EditorWebPath = "../../Web/Server/Framework";
        public const string EditorWebUpdatesPath = EditorWebPath + "/{Framework.Core.PlatformService.buildPlatform} Updates";
        public const string BuildPlayerPath = "BuildCaches/Packages";
        public static readonly string[] BuildScenes = new string[] { "Assets/Scenes/PackMain.unity" };
        public const string AssetsLinkXmlFile = "link.xml";
        public const string BuiltInShaderName = "builtin_shader";
        public const string builtInResourceName = "builtin_resource";

        public string rootEntryPath
        {
            get
            {
                var path = "";
                if (rootEntry != null)
                {
                    path = AssetDatabase.GetAssetPath(rootEntry);
                    if (AssetDatabase.IsValidFolder(path))
                    {
                        path += Path.AltDirectorySeparatorChar;
                    }
                }

                return path;
            }
        }

        public static AssetSettings GetDefault()
        {
            var settings = AssetDatabase.LoadAssetAtPath<AssetSettings>(DefaultAssetSettingsFile);
            if (settings == null)
            {
                throw new Exception("load default asset settings failed!");
            }
            
            return settings;
        }

        public string GetSceneDataSuffix()
        {
            if (!string.IsNullOrWhiteSpace(sceneDataSuffix) && sceneDataSuffix.Length != 0)
            {
                return sceneDataSuffix;
            }
            
            return DefaultSceneDataSuffix;
        }

        public string GetShareAssetSuffix()
        {
            if (!string.IsNullOrWhiteSpace(shareAssetSuffix) && shareAssetSuffix.Length != 0)
            {
                return shareAssetSuffix;
            }

            return DefaultShareAssetSuffix;
        }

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
        
        public string evaluatedDownloadPath
        {
            get
            {
                return StringEvaluator.Evaluate(downloadPath, '[', ']', true);
            }
        }
        
        public bool IsValidAsset(string assetPath)
        {
            var extension = Path.GetExtension(assetPath);
            return !Array.Exists(extensionFilter, filter => filter == extension);
        }

        public bool IsValidAsset(Type assetType)
        {
            var fullName = assetType.FullName;
            return !Array.Exists(typeFilter, filter => filter == fullName);
        }

        public static BuildPlayerOptions GetBuildPlayerOptions(BuildTarget target)
        {
            var options = new BuildPlayerOptions
            {
                scenes = BuildScenes,
                target = target,
                locationPathName = GetBuildPlayerPath(target)
            };

            return options;
        }

        private static string GetBuildPlayerPath(BuildTarget target)
        {
            var productName = PlayerSettings.productName;
            switch (target)
            {
                case BuildTarget.StandaloneWindows:
                case BuildTarget.StandaloneWindows64:
                    return StringUtility.Format("{0}/{1}/{2}.exe", BuildPlayerPath, target, productName);
                case BuildTarget.Android:
                    return StringUtility.Format("{0}/{1}/{2}.apk", BuildPlayerPath, target, productName);
                case BuildTarget.iOS:
                    return StringUtility.Format("{0}/{1}/{2}", BuildPlayerPath, target, productName);
                default:
                    throw new ArgumentOutOfRangeException(nameof(target), target, null);
            }
        }
    }
}