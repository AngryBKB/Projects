using UnityEditor;
using UnityEngine;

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
            scrPos = GUILayout.BeginScrollView(scrPos, GUILayout.Width(position.width), GUILayout.Height(position.height));
            
            if (GUILayout.Button("Test"))
            {
                string path = "aei/few/i/ifewi/ms.png";
                path = System.IO.Path.GetDirectoryName(path);
                Debug.LogError(path);
                
                path = System.IO.Path.GetDirectoryName(path);
                Debug.LogError(path);
                
                GUIUtility.ExitGUI();
            }

            if (GUILayout.Button("Parse Excels"))
            {
                ParseExcels();
                GUIUtility.ExitGUI();
            }
            
            if (GUILayout.Button("Set AssetBundle Label"))
            {
                SetAssetBundleLabel();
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

        private static void ParseExcels()
        {
            ExcelHelper.ParseExcels();
            AssetDatabase.Refresh();
            
            Debug.Log("Parse Excels Complete!");
        }

        private static void SetAssetBundleLabel()
        {
            BuildHelper.SetAssetBundleLabel();
            AssetDatabase.Refresh();
            
            Debug.Log("Set AssetBundle Label Complete!");
        }

        private static void BuildAssetBundle()
        {
            BuildHelper.BuildAssetBundle(EditorUserBuildSettings.activeBuildTarget);
            AssetDatabase.Refresh();
            
            Debug.Log("Build AssetBundle Complete!");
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