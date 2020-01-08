using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;

public class MenuExtensionEditor {
    [MenuItem("Tools/Package/Windows", priority = 1)]
    private static void BuildWindows() {
        BuildHelper.Build(BuildTarget.StandaloneWindows64, PathHelper.Editor_WindowsPackagePath);
        Log.Debug("Build Windows Package Success!");
    }
    
    [MenuItem("Tools/Package/Android", priority = 2)]
    private static void BuildAndroid() {
        BuildHelper.Build(BuildTarget.Android, PathHelper.Editor_AndroidPackagePath);
        Log.Debug("Build Android Package Success!");
    }
    
    [MenuItem("Tools/Package/iOS", priority = 3)]
    private static void BuildiOS() {
        BuildHelper.Build(BuildTarget.iOS, PathHelper.Editor_iOSPackagePath);
        Log.Debug("Build iOS Package Success!");
    }
    
    [MenuItem("Tools/Xlsx/Parse Xlsx")]
    private static void ParseXlsx() {
        XlsxHelper.ParseXlsx();
		
        Log.Debug("Parse Xlsx Success!");
        AssetDatabase.Refresh();
    }

    [MenuItem("Tools/Assets/Build Assets")]
    private static void BuildAssets() {
         BuildHelper.BuildAssets();
         
         Log.Debug("Build Assets Success!");
         AssetDatabase.Refresh();
    }
    
    [MenuItem("Tools/Assets/Build AssetBundle")]
    private static void BuildAssetBundle() {
        BuildHelper.BuildAssetBundle();
        
        Log.Debug("Build AssetBundle Success!");
        AssetDatabase.Refresh();
    }

    [MenuItem("Tools/Assets/Up Load Assets")]
    private static void UploadAssetBundle() {
        BuildHelper.UploadAssetBundle();
        Log.Debug("Upload AssetBundle Success!");
    }
}