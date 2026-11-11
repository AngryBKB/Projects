using System;
using Framework.Logger;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Editor
{
    [CreateAssetMenu(menuName = "Framework/AssetImport/ImporterProcessor/TextureImporterProcessor", fileName = nameof(TextureImporterProcessor))]
    public class TextureImporterProcessor : AssetImporterProcessor
    {
        [SerializeField]
        private Object[] entries;

        public TextureImporterType textureType = TextureImporterType.Default;
        public TextureImporterShape textureShape = TextureImporterShape.Texture2D;
        
        [Space]
        public bool sRGBTexture = true;
        public TextureImporterAlphaSource alphaSource = TextureImporterAlphaSource.FromInput;
        public bool alphaIsTransparency = true;
        
        [Space]
        public TextureImporterNPOTScale npotScale = TextureImporterNPOTScale.None;
        [Tooltip("Read/Write")]
        public bool isReadable = false;
        [Tooltip("Virtual Texture Only")]
        public bool vtOnly = false;
        public bool mipmapEnabled = false;

        [Space]
        public TextureWrapMode wrapMode = TextureWrapMode.Clamp;
        public FilterMode filterMode = FilterMode.Bilinear;

        public int maxTextureSize = 4096;

        [Space]
        public PlatformSettings[] platformSettings = new PlatformSettings[2]
        {
            new PlatformSettings()
            {
                platform = "Android",
                overridden = true,
                maxTextureSize = 4096,
                format = TextureImporterFormat.ASTC_5x5
            },
            new PlatformSettings()
            {
                platform = "iPhone",
                overridden = true,
                maxTextureSize = 4096,
                format = TextureImporterFormat.ASTC_5x5
            }
        };
        
        [Serializable]
        public struct PlatformSettings
        {
            public string platform;
            public bool overridden;
            public int maxTextureSize;
            public TextureImporterFormat format;
        }
        
        public override bool CanProcess(Type importerType)
        {
            return importerType == typeof(TextureImporter);
        }

        public override bool CanProcess(string assetPath)
        {
            if (entries == null)
            {
                return true;
            }
            
            for (var i = 0; i < entries.Length; i++)
            {
                var entry = AssetDatabase.GetAssetPath(entries[i]);
                if (AssetDatabase.IsValidFolder(entry))
                {
                    if (assetPath.StartsWith(entry))
                    {
                        return true;
                    }
                }
                else if (entry == assetPath)
                {
                    return true;
                }
            }

            return false;
        }

        public override void OnImportedAsset(string assetPath)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            if (importer.textureType == textureType
                && importer.textureShape == textureShape
                
                && importer.sRGBTexture == sRGBTexture
                && importer.alphaSource == alphaSource
                && importer.alphaIsTransparency == alphaIsTransparency

                && importer.npotScale == npotScale
                && importer.isReadable == isReadable
                && importer.vtOnly == vtOnly
                && importer.mipmapEnabled == mipmapEnabled

                && importer.wrapMode == wrapMode
                && importer.filterMode == filterMode
                
                && importer.maxTextureSize == maxTextureSize)
            {
                var isPlatformSettingMatch = true;
                foreach (var platformSetting in platformSettings)
                {
                    if (PlatformMatches(importer, platformSetting))
                    {
                        isPlatformSettingMatch = false;
                        break;
                    }
                }
                
                if (isPlatformSettingMatch)
                {
                    return;
                }
            }

            importer.textureType = textureType;
            importer.textureShape = textureShape;
            
            importer.sRGBTexture = sRGBTexture;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.alphaIsTransparency = alphaIsTransparency;
            
            importer.npotScale = npotScale;
            importer.isReadable = isReadable;
            importer.vtOnly = vtOnly;
            importer.mipmapEnabled = mipmapEnabled;
            
            importer.wrapMode = wrapMode;
            importer.filterMode = filterMode;
            
            importer.maxTextureSize = maxTextureSize;
            foreach (var platformSetting in platformSettings)
            {
                SetMobile(importer, platformSetting);
            }
        }
        
        private static bool PlatformMatches(TextureImporter importer, PlatformSettings platformSettings)
        {
            var settings = importer.GetPlatformTextureSettings(platformSettings.platform);
            if (settings == null)
            {
                Log.WarningFormat("Platform settings for {0} not found", platformSettings.platform);
                return true;
            }
            
            return settings.overridden == platformSettings.overridden && settings.maxTextureSize == platformSettings.maxTextureSize && settings.format == platformSettings.format;
        }
        
        private static void SetMobile(TextureImporter importer, PlatformSettings platformSettings)
        {
            var settings = importer.GetPlatformTextureSettings(platformSettings.platform);
            if (settings == null)
            {
                Log.ErrorFormat("Platform settings for {0} not found", platformSettings.platform);
                return;
            }
            
            settings.maxTextureSize = platformSettings.maxTextureSize;
            settings.overridden = platformSettings.overridden;
            settings.format = platformSettings.format;
            importer.SetPlatformTextureSettings(settings);
        }
        
        public override void OnMovedAsset(string assetPath, string movedFromAssetPath)
        {
            OnImportedAsset(assetPath);
        }

        public override void ReimportAll()
        {
            if (entries == null)
            {
                return;
            }

            foreach (var entry in entries)
            {
                var assetPath = AssetDatabase.GetAssetPath(entry);
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ImportRecursive);
            }
        }
    }
}