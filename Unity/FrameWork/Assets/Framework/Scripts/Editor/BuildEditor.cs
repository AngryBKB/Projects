using UnityEditor;

public class BuildEditor {
    [MenuItem("Tools/Build/Android")]
    private static void BuildAndroid() {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android) {
            Log.Error("current active platform is not Android!");
            return;
        }
        
        EditorApplication.ExecuteMenuItem("Tools/Assets/Build");
        BuildPipeline.BuildPlayer(new string[]{ }, PathHelper.Editor_BuildAndroidPackagePath, BuildTarget.Android,
            BuildOptions.None);
        Log.Debug("Build Android Installation Package Success!");
    }
}