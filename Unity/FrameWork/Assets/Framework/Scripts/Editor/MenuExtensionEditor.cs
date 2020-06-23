using System.IO;
using Framework.Core;
using UnityEditor;

namespace Framework.Editor {
    public class MenuExtensionEditor {
        #region Package

        [MenuItem("Tools/Package/Windows", priority = 1)]
        private static void BuildWindows() {
            BuildHelper.Build(BuildTarget.StandaloneWindows64, PathUtility.EditorWindowsPackagePath);
            Log.Debug("Build Windows Package Success!");
        }
    
        [MenuItem("Tools/Package/Android", priority = 2)]
        private static void BuildAndroid() {
            BuildHelper.Build(BuildTarget.Android, PathUtility.EditorAndroidPackagePath);
            Log.Debug("Build Android Package Success!");
        }
    
        [MenuItem("Tools/Package/iOS", priority = 3)]
        private static void BuildiOS() {
            BuildHelper.Build(BuildTarget.iOS, PathUtility.EditoriOSPackagePath);
            Log.Debug("Build iOS Package Success!");
        }

        #endregion

        #region Xlsx

        [MenuItem("Tools/Xlsx/Parse Xlsx")]
        private static void ParseXlsx() {
            XlsxHelper.ParseXlsx();
		
            Log.Debug("Parse Xlsx Success!");
            AssetDatabase.Refresh();
        }

        #endregion

        #region Assets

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

        #endregion

        #region UI

        [MenuItem("Tools/Creat UI Root")]
        private static void CreateUIRoot() {
            UIRoot.CreateUIRoot();
        }

        #endregion

        #region TexturePacker

                [MenuItem("Assets/TexturePacker/Export", validate = true)]
                private static bool ExporterValid() {
                    var guids = Selection.assetGUIDs;
                    return guids != null && guids.Length == 1;
                }
            
                [MenuItem("Assets/TexturePacker/Export")]
                private static void Export() {
                    var assetPath = AssetDatabase.GUIDToAssetPath(Selection.assetGUIDs[0]);
                    var exporterDirectoryInfo = File.Exists(assetPath) ? new FileInfo(assetPath).Directory : new DirectoryInfo(assetPath);
        
                    var spritesPath = Path.Combine(exporterDirectoryInfo.FullName, "..Sprites");
                    var outputPath = Path.Combine(exporterDirectoryInfo.FullName, exporterDirectoryInfo.Name);
                
                    ProcessHelper.RunWithCmd("TexturePacker",
                        $"--format unity-texture2d --force-squared --sheet {outputPath}.png --data {outputPath}.tpsheet {spritesPath}");
                    AssetDatabase.Refresh();
                }

        #endregion
    }
}