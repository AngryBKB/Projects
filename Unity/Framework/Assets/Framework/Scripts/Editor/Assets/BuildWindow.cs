using System;
using Framework.Core;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    public class BuildWindow : EditorWindow
    {
        private Vector2 scrPos;

        [MenuItem("Tools/Build Window")]
        private static void Open()
        {
            GetWindow(typeof(BuildWindow));
        }

        private void OnEnable()
        {
            titleContent = new GUIContent("Build Window");
        }

        private void OnGUI()
        {
            scrPos = GUILayout.BeginScrollView(scrPos, GUILayout.Width(position.width), GUILayout.Height(position.height));
            if (GUILayout.Button("Parse Excels"))
            {
                ParseExcels();
                GUIUtility.ExitGUI();
            }

            if (GUILayout.Button("Build AssetBundle"))
            {
                BuildAssetBundle();
                GUIUtility.ExitGUI();
            }
            
            if (GUILayout.Button("Copy AssetBundle To LoadPath"))
            {
                CopyAssetBundleToLoadPath();
                GUIUtility.ExitGUI();
            }

            if (GUILayout.Button("Clear Hot AssetBundle"))
            {
                ClearHotAssetBundle();
                GUIUtility.ExitGUI();
            }

            if (GUILayout.Button("Gen Hot AssetBundle"))
            {
                GenHotAssetBundle();
                GUIUtility.ExitGUI();
            }

            EditorGUILayout.Space();

            if (GUILayout.Button("Open PersistentData Path"))
            {
                Application.OpenURL(Application.persistentDataPath);
                GUIUtility.ExitGUI();
            }

            if (GUILayout.Button("Open Server Path"))
            {
                Application.OpenURL($"{Environment.CurrentDirectory}/{PathUtility.EditorUploadServerPath}");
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

        private static void BuildAssetBundle()
        {
            BuildHelper.BuildAssetBundle(EditorUserBuildSettings.activeBuildTarget);
            AssetDatabase.Refresh();
            
            Debug.Log("Build AssetBundle Complete!");
        }

        private static void CopyAssetBundleToLoadPath()
        {
            BuildHelper.CopyAssetBundleToLoadPath();
            AssetDatabase.Refresh();
            
            Debug.Log("Copy AssetBundle Complete!");
        }

        private static void ClearHotAssetBundle()
        {
            BuildHelper.ClearHotAssetBundle();
            
            Debug.Log("Clear Hot AssetBundle Complete!");
        }

        private static void GenHotAssetBundle()
        {
            BuildHelper.GenHotAssetBundle();
            
            Debug.Log("Gen Hot AssetBundle Complete!");
        }
    }
}