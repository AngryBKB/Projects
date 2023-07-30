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
            
            GUILayout.Label("Excel");
            if (GUILayout.Button("Parse Excels"))
            {
                ParseExcels();
                GUIUtility.ExitGUI();
            }

            EditorGUILayout.Space();

            GUILayout.Label("AssetBundle");
            if (GUILayout.Button("Build AssetBundle"))
            {
                BuildAssetBundle();
                GUIUtility.ExitGUI();
            }

            if (GUILayout.Button("Build AssetBundle(Force)"))
            {
                BuildAssetBundle(true);
                GUIUtility.ExitGUI();
            }
            
            if (GUILayout.Button("Copy AssetBundle To LoadPath"))
            {
                CopyAssetBundleToLoadPath();
                GUIUtility.ExitGUI();
            }
            
            if (GUILayout.Button("Clear Updates AssetBundle"))
            {
                ClearUpdatesAssetBundle();
                GUIUtility.ExitGUI();
            }

            if (GUILayout.Button("Gen Updates AssetBundle"))
            {
                GenUpdatesAssetBundle();
                GUIUtility.ExitGUI();
            }
            
            EditorGUILayout.Space();
            
            if (GUILayout.Button("Clear Web Updates AssetBundle"))
            {
                ClearWebUpdatesAssetBundle();
                GUIUtility.ExitGUI();
            }
            
            if (GUILayout.Button("Upload Updates AssetBundle To Web"))
            {
                UploadUpdatesAssetBundleToWeb();
                GUIUtility.ExitGUI();
            }

            EditorGUILayout.Space();

            GUILayout.Label("Folder");
            if (GUILayout.Button("Open PersistentData Path"))
            {
                Application.OpenURL(Application.persistentDataPath);
                GUIUtility.ExitGUI();
            }

            if (GUILayout.Button("Open Web Path"))
            {
                Application.OpenURL($"{Environment.CurrentDirectory}/{AssetSettings.EditorWebPath}");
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

        private static void BuildAssetBundle(bool force = false)
        {
            var parameter = new BuildParameters
            {
                force = force,
                buildTarget = EditorUserBuildSettings.activeBuildTarget,
                assetSettings = AssetSettings.GetDefault()
            };
            
            var builder = new AssetsBuilder();
            builder.Build(parameter);
            
            Debug.Log("Build AssetBundle Complete!");
        }

        private static void CopyAssetBundleToLoadPath()
        {
            BuildHelper.CopyAssetBundleToLoadPath();
            AssetDatabase.Refresh();
            
            Debug.Log("Copy AssetBundle Complete!");
        }

        private static void ClearUpdatesAssetBundle()
        {
            BuildHelper.ClearUpdatesAssetBundle();
            
            Debug.Log("Clear Updates AssetBundle Complete!");
        }

        private static void GenUpdatesAssetBundle()
        {
            BuildHelper.GenUpdatesAssetBundle();
            
            Debug.Log("Gen Updates AssetBundle Complete!");
        }

        private static void ClearWebUpdatesAssetBundle()
        {
            BuildHelper.ClearWebUpdatesAssetBundle();
            
            Debug.Log("Clear Web Updates AssetBundle Complete!");
        }
        
        private static void UploadUpdatesAssetBundleToWeb()
        {
            BuildHelper.UploadUpdatesAssetBundleToWeb();
            
            Debug.Log("Upload Updates AssetBundle Complete!");
        }
    }
}