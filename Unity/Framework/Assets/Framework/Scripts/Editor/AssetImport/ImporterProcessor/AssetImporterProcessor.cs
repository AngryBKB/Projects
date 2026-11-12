using UnityEngine;
using System;
using UnityEditor;

namespace Framework.Editor
{
    public abstract class AssetImporterProcessor : ScriptableObject
    {
        [SerializeField]
        protected UnityEngine.Object[] entries;
        
        public abstract bool CanProcess(Type importerType);

        public virtual bool CanProcess(string assetPath)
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

        public virtual void OnPreprocessAsset(AssetImporter assetImporter, string assetPath)
        {
            
        }
        
        public virtual void OnImportedAsset(string assetPath)
        {
            
        }
        
        public virtual void OnMovedAsset(string assetPath, string movedFromAssetPath)
        {
            
        }
        
        public virtual void OnDeletedAsset(string assetPath)
        {
            
        }

        public virtual void ReimportAll()
        {
            if (entries == null)
            {
                return;
            }

            const ImportAssetOptions options = ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ImportRecursive;
            foreach (var entry in entries)
            {
                var assetPath = AssetDatabase.GetAssetPath(entry);
                AssetDatabase.ImportAsset(assetPath, options);
            }
        }
    }
}