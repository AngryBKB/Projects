using UnityEditor;

namespace Framework.Editor {
    public class BuildAssetEditor {
        // [MenuItem("Tools/Assets/Build Assets")]
        // private static void BuildAssets() {
        //     BuildHelper.BuildAssets();
        //  
        //     Log.Debug("Build Assets Success!");
        //     AssetDatabase.Refresh();
        // }
    
        [MenuItem("Tools/Assets/Build AssetBundle")]
        private static void BuildAssetBundle() {
            BuildHelper.BuildAssetBundle(EditorUserBuildSettings.activeBuildTarget);
        
            Log.Debug("Build AssetBundle Success!");
            AssetDatabase.Refresh();
        }

        [MenuItem("Tools/Assets/Upload AssetBundle")]
        private static void UploadAssetBundle() {
            BuildHelper.UploadAssetBundle();
            Log.Debug("Upload AssetBundle Success!");
        }
        
        [MenuItem("Tools/Assets/Gen Hot AssetBundle")]
        private static void GenHotAssetBundle() {
            BuildHelper.GenHotAssetBundle();
            Log.Debug("Gen Hot AssetBundle Success!");
        }
    }
}