using UnityEditor;

public class BuildEditor {
    [MenuItem("Tools/Build/Windows", priority = 1)]
    private static void BuildWindows() {
        const BuildTarget target = BuildTarget.StandaloneWindows64;
        if (EditorUserBuildSettings.activeBuildTarget == target
            || EditorUserBuildSettings.SwitchActiveBuildTarget(BuildPipeline.GetBuildTargetGroup(target), target))
        {
            EditorApplication.ExecuteMenuItem("Tools/Assets/Build");
            BuildPipeline.BuildPlayer(new string[]{ }, PathHelper.Editor_BuildWindowsPackagePath, BuildTarget.StandaloneWindows64,
                BuildOptions.None);
            Log.Debug("Build Windows Installation Package Success!");
        }
    }
    
    [MenuItem("Tools/Build/Android", priority = 2)]
    private static void BuildAndroid() {
        const BuildTarget target = BuildTarget.Android;
        if (EditorUserBuildSettings.activeBuildTarget == target
            || EditorUserBuildSettings.SwitchActiveBuildTarget(BuildPipeline.GetBuildTargetGroup(target), target)) {
            EditorApplication.ExecuteMenuItem("Tools/Assets/Build");
            BuildPipeline.BuildPlayer(new string[]{ }, PathHelper.Editor_BuildAndroidPackagePath, BuildTarget.Android,
                BuildOptions.None);
            Log.Debug("Build Android Installation Package Success!");
        }
    }
    
    [MenuItem("Tools/Build/iOS", priority = 3)]
    private static void BuildiOS() {
        const BuildTarget target = BuildTarget.iOS;
        if (EditorUserBuildSettings.activeBuildTarget == target
            || EditorUserBuildSettings.SwitchActiveBuildTarget(BuildPipeline.GetBuildTargetGroup(target), target)) {
            EditorApplication.ExecuteMenuItem("Tools/Assets/Build");
            BuildPipeline.BuildPlayer(new string[] { }, PathHelper.Editor_BuildiOSPackagePath, BuildTarget.iOS,
                BuildOptions.None);
            Log.Debug("Build iOS Installation Package Success!");
        }
    }
}