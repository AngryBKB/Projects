using UnityEditor;
using UnityEngine;
using Framework.Core;

namespace Framework.Editor
{
    public class BuildEditor : EditorWindow
    {
        private Vector2 scrPos;

        [MenuItem("Tools/Build Window")]
        private static void Open()
        {
            GetWindow(typeof(BuildEditor));
        }

        private void OnEnable()
        {
            titleContent = new GUIContent("Build Window");
        }

        private void OnGUI()
        {
            scrPos = GUILayout.BeginScrollView(scrPos, GUILayout.Width(position.width),
                GUILayout.Height(position.height));

            if (GUILayout.Button("Parse Xlsx"))
            {
                ParseXlsx();
                GUIUtility.ExitGUI();
            }

            if (GUILayout.Button("Build AssetBundle"))
            {
                BuildAssetBundle();
                GUIUtility.ExitGUI();
            }

            if (GUILayout.Button("Upload AssetBundle"))
            {
                UploadAssetBundle();
                GUIUtility.ExitGUI();
            }

            if (GUILayout.Button("Gen Hot AssetBundle"))
            {
                GenHotAssetBundle();
                GUIUtility.ExitGUI();
            }

            GUILayout.EndScrollView();
        }

        private static void ParseXlsx()
        {
            XlsxHelper.ParseXlsx();

            Debug.Log("Parse Xlsx Complete!");
            AssetDatabase.Refresh();
        }

        private static void BuildAssetBundle()
        {
            BuildHelper.BuildAssetBundle(EditorUserBuildSettings.activeBuildTarget);

            Debug.Log("Build AssetBundle Complete!");
            AssetDatabase.Refresh();
        }

        private static void UploadAssetBundle()
        {
            BuildHelper.UploadAssetBundle();
            Debug.Log("Upload AssetBundle Complete!");
        }

        private static void GenHotAssetBundle()
        {
            BuildHelper.GenHotAssetBundle();
            Debug.Log("Gen Hot AssetBundle Complete!");
        }
    }
}