using System;

namespace Examples.Editor
{
    public interface IAssetPostprocessor
    {
        Type importerType { get; }
        void OnImportedAsset(string assetPath);
        void OnDeletedAsset(string assetPath);
        void OnMovedAsset(string assetPath, string movedFromAssetPath);
    }
}