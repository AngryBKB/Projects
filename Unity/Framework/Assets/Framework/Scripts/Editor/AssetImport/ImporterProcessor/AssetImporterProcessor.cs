using UnityEngine;
using System;

namespace Framework.Editor
{
    public abstract class AssetImporterProcessor : ScriptableObject
    {
        public abstract bool CanProcess(Type importerType);

        public virtual bool CanProcess(string assetPath)
        {
            return true;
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