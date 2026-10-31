using System;
using System.Collections.Generic;
using UnityEditor;

namespace Examples.Editor
{
    public class AssetPostprocessor : UnityEditor.AssetPostprocessor
    {
        private static readonly Dictionary<Type, List<IAssetPostprocessor>> assetPostprocessorDic = new Dictionary<Type, List<IAssetPostprocessor>>(32);
        
        private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
        {
            var importerTypes = AssetDatabase.GetImporterTypes(importedAssets);
            for (var i = 0; i < importerTypes.Length; i++)
            {
                if (importerTypes[i] == null)
                {
                    continue;
                }

                if (assetPostprocessorDic.TryGetValue(importerTypes[i], out var processors))
                {
                    foreach (var processor in processors)
                    {
                        processor.OnImportedAsset(importedAssets[i]);
                    }
                }
            }
            
            // importerTypes = AssetDatabase.GetImporterTypes(deletedAssets);
            // for (var i = 0; i < importerTypes.Length; i++)
            // {
            //     if (assetPostprocessorDic.TryGetValue(importerTypes[i], out var processors))
            //     {
            //         foreach (var processor in processors)
            //         {
            //             processor.OnDeletedAsset(deletedAssets[i]);
            //         }
            //     }
            // }
            
            importerTypes = AssetDatabase.GetImporterTypes(movedAssets);
            for (var i = 0; i < importerTypes.Length; i++)
            {
                if (importerTypes[i] == null)
                {
                    continue;
                }

                if (assetPostprocessorDic.TryGetValue(importerTypes[i], out var processors))
                {
                    foreach (var processor in processors)
                    {
                        processor.OnMovedAsset(movedAssets[i], movedFromAssetPaths[i]);
                    }
                }
            }
        }

        public static void RegisterPostprocessor(IAssetPostprocessor postprocessor)
        {
            if (!assetPostprocessorDic.TryGetValue(postprocessor.importerType, out var processors))
            {
                processors = new List<IAssetPostprocessor>();
                assetPostprocessorDic.Add(postprocessor.importerType, processors);
            }

            processors.Add(postprocessor);
        }
    }
}