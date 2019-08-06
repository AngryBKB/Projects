using System.IO;
using UnityEditor;

public class BuildEditor {
    [MenuItem("Tools/Build/Windows", priority = 1)]
    private static void BuildWindows() {
        if (Build(BuildTarget.StandaloneWindows64, PathHelper.Editor_BuildWindowsPackagePath)) {
            Log.Debug("Build Windows Package Success!");
        }
    }
    
    [MenuItem("Tools/Build/Android", priority = 2)]
    private static void BuildAndroid() {
        if (Build(BuildTarget.Android, PathHelper.Editor_BuildAndroidPackagePath)) {
            Log.Debug("Build Android Package Success!");
        }
    }
    
    [MenuItem("Tools/Build/iOS", priority = 3)]
    private static void BuildiOS() {
        if (Build(BuildTarget.iOS, PathHelper.Editor_BuildiOSPackagePath)) {
            Log.Debug("Build iOS Package Success!");
        }
    }

    private static bool Build(BuildTarget target, string outputPath) {
        if (EditorUserBuildSettings.activeBuildTarget == target
            || EditorUserBuildSettings.SwitchActiveBuildTarget(BuildPipeline.GetBuildTargetGroup(target), target)) {
            EditorApplication.ExecuteMenuItem("Tools/Assets/Build");
            HideResources(() => BuildPipeline.BuildPlayer(new string[] { }, outputPath, target, BuildOptions.None));
            return true;
        }

        return false;
    }

    private static void HideResources(Callback onHiding) {
        DirectoryInfo directoryInfo = new DirectoryInfo("Assets/Resources");
        directoryInfo.MoveTo("Assets/..Resources");
        File.Delete("Assets/Resources.meta");
        AssetDatabase.Refresh();

        onHiding();
        
        directoryInfo = new DirectoryInfo("Assets/..Resources");
        directoryInfo.MoveTo("Assets/Resources");
        AssetDatabase.Refresh();
    }
}