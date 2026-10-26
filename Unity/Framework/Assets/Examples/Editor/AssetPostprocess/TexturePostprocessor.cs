using System;
using UnityEditor;
using UnityEngine;

namespace Examples.Editor
{
    public class TexturePostprocessor : IAssetPostprocessor
    {
        private static readonly string[] includePrefixes =
        {
            "Assets/Contents/Textures/Cursor/",
            "Assets/Contents/Textures/Ability/",
            "Assets/Contents/Textures/Background/",
        };

        public Type importerType
        {
            get
            {
                return typeof(TextureImporter);
            }
        }

        public void OnImportedAsset(string assetPath)
        {
            if (!IsIncluded(assetPath))
            {
                return;
            }

            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null || importer.textureType != TextureImporterType.Default)
            {
                return;
            }

            var alphaIsTransparency = importer.DoesSourceTextureHaveAlpha();
            if (importer.mipmapEnabled == false
                && importer.maxTextureSize == 4096
                && importer.wrapMode == TextureWrapMode.Clamp
                && importer.filterMode == FilterMode.Bilinear
                && importer.npotScale == TextureImporterNPOTScale.None
                && importer.alphaSource == TextureImporterAlphaSource.FromInput
                && importer.alphaIsTransparency == alphaIsTransparency
                && PlatformMatches(importer, "Android")
                && PlatformMatches(importer, "iPhone"))
            {
                return;
            }

            importer.mipmapEnabled = false;
            importer.maxTextureSize = 4096;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.alphaIsTransparency = alphaIsTransparency;
            SetMobile(importer, "Android");
            SetMobile(importer, "iPhone");
            importer.SaveAndReimport();
        }

        public void OnDeletedAsset(string assetPath)
        {
            
        }

        public void OnMovedAsset(string assetPath, string movedFromAssetPath)
        {
            OnImportedAsset(assetPath);
        }

        private static bool IsIncluded(string assetPath)
        {
            for (var i = 0; i < includePrefixes.Length; i++)
            {
                if (assetPath.StartsWith(includePrefixes[i]))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool PlatformMatches(TextureImporter importer, string platform)
        {
            var settings = importer.GetPlatformTextureSettings(platform);
            return settings.overridden
                && settings.maxTextureSize == importer.maxTextureSize
                && settings.format == TextureImporterFormat.ASTC_5x5;
        }

        private static void SetMobile(TextureImporter importer, string platform)
        {
            var settings = importer.GetPlatformTextureSettings(platform);
            settings.maxTextureSize = importer.maxTextureSize;
            settings.overridden = true;
            settings.format = TextureImporterFormat.ASTC_5x5;
            importer.SetPlatformTextureSettings(settings);
        }

        [InitializeOnLoadMethod]
        private static void Register()
        {
            AssetPostprocessor.RegisterPostprocessor(new TexturePostprocessor());
        }
    }
}
