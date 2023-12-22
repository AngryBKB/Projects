using System;
using System.IO;
using Framework.Core;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Editor
{
    [CreateAssetMenu(menuName = "Framework/Assets/Settings", fileName = nameof(AssetSettings), order = 2)]
    public class AssetSettings : ScriptableObject
    {
        public string version;
        public Object rootEntry;
        public AssemblyContainer assemblyContainer;
        public BuildPipeline buildPipeline = BuildPipeline.Builtin;
        public CompressMethod compressMethod = CompressMethod.LZ4;
        public BundleNamingMethod bundleNamingMethod = BundleNamingMethod.BundleName;
        public BundleEncryptionMethod encryptionMethod = BundleEncryptionMethod.None;
        public byte encryptionKey = 32;
        public char replaceExtensionSeparatorCharWith = '_';
        public bool bundleNamingRemoveRootEntryPath = true;
        public bool assetLoadNameRemoveRootEntryPath = true;
        public string shareAssetSuffix = DefaultShareAssetSuffix;
        public string builtInShaderName = DefaultBuiltInShaderName;
        public string builtInResourceName = DefaultBuiltInResourceName;

        [SerializeField]
        private string buildAssetsPath = "BuildCaches/Assets";

        [SerializeField]
        public string downloadUrl = "http://127.0.0.1:7789/Framework";
        
        [SerializeField]
        private string loadPath = "{UnityEngine.Application.streamingAssetsPath}";
        
        [SerializeField]
        private string downloadPath = "{UnityEngine.Application.persistentDataPath}";

        [SerializeField]
        private string[] extensionFilter =
        {
            ".cs",
            ".dll",
            ".so",
            ".meta"
        };

        [SerializeField]
        private string[] typeFilter =
        {
            "UnityEditor.LightingDataAsset",
            "UnityEngine.U2D.SpriteAtlas"
        };

        [SerializeField]
        private AssetGroup[] groups;

        public const string DefaultShareAssetSuffix = "_share";
        public const string DefaultBuiltInShaderName = "builtin_shader";
        public const string DefaultBuiltInResourceName = "builtin_resource";
        public const string AssetsLinkXmlFile = "link.xml";
        public const string UpdatesPathSuffix = "Updates";
        public const string TempUpdatesPathSuffix = "Updates Temp";
        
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

        public AssetGroup[] GetGroups()
        {
            return groups;
        }

        public string GetShareAssetSuffix()
        {
            if (!string.IsNullOrWhiteSpace(shareAssetSuffix) && shareAssetSuffix.Length != 0)
            {
                return shareAssetSuffix;
            }

            return DefaultShareAssetSuffix;
        }

        public string GetBuiltInShaderName()
        {
            if (!string.IsNullOrWhiteSpace(builtInShaderName) && builtInShaderName.Length != 0)
            {
                return builtInShaderName;
            }
            
            return DefaultBuiltInShaderName;
        }

        public string GetBuiltInResourceName()
        {
            if (!string.IsNullOrWhiteSpace(builtInResourceName) && builtInResourceName.Length != 0)
            {
                return builtInResourceName;
            }
            
            return DefaultBuiltInResourceName;
        }
        
        public string GetUpdatesPath(BuildTarget buildTarget)
        {
            var platform = PlatformService.GetPlatformFrom(buildTarget);
            return StringUtility.Format("{0}/{1} {2}", buildAssetsPath, platform, UpdatesPathSuffix);
        }

        public string GetDownloadUrl(BuildTarget buildTarget)
        {
            var platform = PlatformService.GetPlatformFrom(buildTarget);
            return StringUtility.Format("{0}/{1} {2}", downloadUrl, platform, UpdatesPathSuffix);
        }
        
        public string GetLoadPath(BuildTarget buildTarget)
        {
            var platform = PlatformService.GetPlatformFrom(buildTarget);
            return StringUtility.Format("{0}/{1}", loadPath, platform);
        }
        
        public string GetDownloadPath(BuildTarget buildTarget)
        {
            var platform = PlatformService.GetPlatformFrom(buildTarget);
            return StringUtility.Format("{0}/{1} {2}", downloadPath, platform, UpdatesPathSuffix);
        }
        
        public string GetDownloadTempPath(BuildTarget buildTarget)
        {
            var platform = PlatformService.GetPlatformFrom(buildTarget);
            return StringUtility.Format("{0}/{1} {2}", downloadPath, platform, TempUpdatesPathSuffix);
        }

        public string GetBuildAssetsPath(BuildTarget buildTarget)
        {
            var platform = PlatformService.GetPlatformFrom(buildTarget);
            return StringUtility.Format("{0}/{1}", buildAssetsPath, platform);
        }

        public string GetAssetBundleVariant()
        {
            return "";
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
    }
}