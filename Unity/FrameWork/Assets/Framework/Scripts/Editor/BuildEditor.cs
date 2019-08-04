using UnityEditor;

public class BuildEditor {
    [MenuItem("Tools/Build/Android")]
    private static void BuildAndroid() {
        PreReady();

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android) {
            Log.Error("current active platform is not Android!");
            return;
        }

        BuildPipeline.BuildPlayer(new string[]{ }, PathHelper.Editor_BuildAndroidPackagePath, BuildTarget.Android,
            BuildOptions.None);
    }

    private static void PreReady() {
        EditorApplication.ExecuteMenuItem("Tools/Parse Xlsx");
        EditorApplication.ExecuteMenuItem("Tools/AssetBundle/打包");
    }
}