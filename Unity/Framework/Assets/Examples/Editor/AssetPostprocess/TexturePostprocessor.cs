using System;
using UnityEditor;
using UnityEngine;

namespace Examples.Editor
{
    public class TexturePostprocessor : IAssetPostprocessor
    {
        private string[] ignoreStr = new string[] { "GPUDriven" };
        
        public Type importerType
        {
            get
            {
                return typeof(TextureImporter);
            }
        }

        public void OnImportedAsset(string assetPath)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
            if (importer.textureType == TextureImporterType.Default)
            {
                if (!assetPath.StartsWith("Assets/Contents/Textures/"))
                {
                    return;
                }

                foreach (var ignore in ignoreStr)
                {
                    if (assetPath.Contains(ignore))
                    {
                        return;
                    }
                }
                
                importer.mipmapEnabled = false;
                importer.maxTextureSize = 4096;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.filterMode = FilterMode.Bilinear;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.alphaSource = TextureImporterAlphaSource.FromInput;
                importer.alphaIsTransparency = importer.DoesSourceTextureHaveAlpha();
            
                var androidSettings = importer.GetPlatformTextureSettings("Android");
                androidSettings.maxTextureSize = importer.maxTextureSize;
                androidSettings.overridden = true;
                androidSettings.format = TextureImporterFormat.ASTC_5x5;
                importer.SetPlatformTextureSettings(androidSettings);
            
                var iosSettings = importer.GetPlatformTextureSettings("iPhone");
                iosSettings.maxTextureSize = importer.maxTextureSize;
                iosSettings.overridden = true;
                iosSettings.format = TextureImporterFormat.ASTC_5x5;
                importer.SetPlatformTextureSettings(iosSettings);
            }
        }

        public void OnDeletedAsset(string assetPath)
        {
            
        }

        public void OnMovedAsset(string assetPath, string movedFromAssetPath)
        {
            OnImportedAsset(assetPath);
        }

        [InitializeOnLoadMethod]
        private static void Register()
        {
            AssetPostprocessor.RegisterPostprocessor(new TexturePostprocessor());
        }
    }
}