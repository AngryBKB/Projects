
namespace Framework.Editor
{
    public class AssetPostprocessor : UnityEditor.AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            var assetImportSetting = BuildSettings.GetDefault().GetAssetImportSetting();
            if (assetImportSetting != null)
            {
                assetImportSetting.OnPreprocessTexture(assetImporter, assetPath);
            }
        }

        private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
        {
            var assetImportSetting = BuildSettings.GetDefault().GetAssetImportSetting();
            if (assetImportSetting != null)
            {
                assetImportSetting.OnPostprocessAllAssets(importedAssets, deletedAssets, movedAssets, movedFromAssetPaths);
            }
        }
    }
}