//using Framework.Core;
//using UnityEditor;
//
//namespace Framework.Editor
//{
//    public class BuildPackageEditor
//    {
//        [MenuItem("Tools/Package/Windows", priority = 1)]
//        private static void BuildWindows()
//        {
//            BuildHelper.Build(BuildTarget.StandaloneWindows64, PathUtility.EditorWindowsPackagePath);
//            Log.Debug("Build Windows Package Success!");
//        }
//
//        [MenuItem("Tools/Package/Android", priority = 2)]
//        private static void BuildAndroid()
//        {
//            BuildHelper.Build(BuildTarget.Android, PathUtility.EditorAndroidPackagePath);
//            Log.Debug("Build Android Package Success!");
//        }
//
//        [MenuItem("Tools/Package/iOS", priority = 3)]
//        private static void BuildiOS()
//        {
//            BuildHelper.Build(BuildTarget.iOS, PathUtility.EditoriOSPackagePath);
//            Log.Debug("Build iOS Package Success!");
//        }
//    }
//}