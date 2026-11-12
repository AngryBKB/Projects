using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    [CreateAssetMenu(menuName = "Framework/AssetImport/AssetImportSetting", fileName = nameof(AssetImportSetting))]
    public class AssetImportSetting : ScriptableObject
    {
        public List<AssetImporterProcessor> processors = new List<AssetImporterProcessor>();

        public void OnPreprocessTexture(AssetImporter assetImporter, string assetPath)
        {
            foreach (var processor in processors)
            {
                if (processor.CanProcess(assetImporter.GetType()) && processor.CanProcess(assetPath))
                {
                    processor.OnPreprocessAsset(assetImporter, assetPath);
                }
            }
        }
        
        public void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
        {
            var importerTypes = AssetDatabase.GetImporterTypes(importedAssets);
            for (var i = 0; i < importerTypes.Length; i++)
            {
                var importerType = importerTypes[i];
                if (importerType == null)
                {
                    continue;
                }
                
                var assetPath = importedAssets[i];
                foreach (var processor in processors)
                {
                    if (processor.CanProcess(importerType) && processor.CanProcess(assetPath))
                    {
                        processor.OnImportedAsset(assetPath);
                    }
                }
            }
            
            importerTypes = AssetDatabase.GetImporterTypes(deletedAssets);
            for (var i = 0; i < importerTypes.Length; i++)
            {
                var importerType = importerTypes[i];
                if (importerType == null)
                {
                    continue;
                }
                
                var assetPath = deletedAssets[i];
                foreach (var processor in processors)
                {
                    if (processor.CanProcess(importerType) && processor.CanProcess(assetPath))
                    {
                        processor.OnDeletedAsset(assetPath);
                    }
                }
            }
            
            importerTypes = AssetDatabase.GetImporterTypes(movedAssets);
            for (var i = 0; i < importerTypes.Length; i++)
            {
                var importerType = importerTypes[i];
                if (importerType == null)
                {
                    continue;
                }

                var assetPath = movedAssets[i];
                foreach (var processor in processors)
                {
                    if (processor.CanProcess(importerType) && processor.CanProcess(assetPath))
                    {
                        processor.OnMovedAsset(assetPath, movedFromAssetPaths[i]);
                    }
                }
            }
        }
    }
}