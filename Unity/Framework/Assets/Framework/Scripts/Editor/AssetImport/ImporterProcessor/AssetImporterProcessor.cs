using UnityEngine;
using System;
using UnityEditor;

namespace Framework.Editor
{
    public abstract class AssetImporterProcessor : ScriptableObject
    {
        public abstract bool CanProcess(Type importerType);

        public virtual bool CanProcess(string assetPath)
        {
            return true;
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
            
        }
    }
}