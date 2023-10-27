using System;
using Framework.Core;
using HybridCLR.Editor.Commands;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    public class BuildWindow : EditorWindow
    {
        private Vector2 scrPos;

        [MenuItem("Tools/Assets/Build Window", priority = 2)]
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
                EditorApplication.delayCall += ParseExcels;
            }

            EditorGUILayout.Space();

            GUILayout.Label("AssetBundle");
            if (GUILayout.Button("Build AssetBundle"))
            {
                EditorApplication.delayCall += () => BuildAssetBundle();
            }

            if (GUILayout.Button("Build AssetBundle(Force)"))
            {
                EditorApplication.delayCall += () => BuildAssetBundle(true);
            }
            
            if (GUILayout.Button("Copy AssetBundle To LoadPath"))
            {
                EditorApplication.delayCall += CopyAssetBundleToLoadPath;
            }
            
            if (GUILayout.Button("Clear Updates AssetBundle"))
            {
                EditorApplication.delayCall += ClearUpdatesAssetBundle;
            }

            if (GUILayout.Button("Gen Updates AssetBundle"))
            {
                EditorApplication.delayCall += GenUpdatesAssetBundle;
            }
            
            EditorGUILayout.Space();
            
            if (GUILayout.Button("Clear Web Updates AssetBundle"))
            {
                EditorApplication.delayCall += ClearWebUpdatesAssetBundle;
            }
            
            if (GUILayout.Button("Upload Updates AssetBundle To Web"))
            {
                EditorApplication.delayCall += UploadUpdatesAssetBundleToWeb;
            }

            EditorGUILayout.Space();
            
            GUILayout.Label("Build");
            if (GUILayout.Button($"Build ({EditorUserBuildSettings.activeBuildTarget})"))
            {
                EditorApplication.delayCall += BuildPlayer;
            }

            EditorGUILayout.Space();

            GUILayout.Label("Folder");
            if (GUILayout.Button("Open PersistentData Path"))
            {
                EditorApplication.delayCall += () => Application.OpenURL(Application.persistentDataPath);
            }

            if (GUILayout.Button("Open Web Path"))
            {
                EditorApplication.delayCall += OpenWebPath;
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
            BuildHelper.CopyAssetBundleToLoadPath(EditorUserBuildSettings.activeBuildTarget);
            AssetDatabase.Refresh();
            
            Debug.Log("Copy AssetBundle Complete!");
        }

        private static void ClearUpdatesAssetBundle()
        {
            BuildHelper.ClearUpdatesAssetBundle(EditorUserBuildSettings.activeBuildTarget);
            
            Debug.Log("Clear Updates AssetBundle Complete!");
        }

        private static void GenUpdatesAssetBundle()
        {
            BuildHelper.GenUpdatesAssetBundle(EditorUserBuildSettings.activeBuildTarget);
            
            Debug.Log("Gen Updates AssetBundle Complete!");
        }

        private static void ClearWebUpdatesAssetBundle()
        {
            BuildHelper.ClearWebUpdatesAssetBundle(EditorUserBuildSettings.activeBuildTarget);
            
            Debug.Log("Clear Web Updates AssetBundle Complete!");
        }
        
        private static void UploadUpdatesAssetBundleToWeb()
        {
            BuildHelper.UploadUpdatesAssetBundleToWeb(EditorUserBuildSettings.activeBuildTarget);
            
            Debug.Log("Upload Updates AssetBundle Complete!");
        }

        private static void BuildPlayer()
        {
            var settings = AssetSettings.GetDefault();
            var options = settings.GetBuildPlayerOptions(EditorUserBuildSettings.activeBuildTarget);
            PrebuildCommand.GenerateAll();
            UnityEditor.BuildPipeline.BuildPlayer(options);
            
            Debug.Log("Build Player Complete!");
        }

        private static void OpenWebPath()
        {
            var settings = AssetSettings.GetDefault();
            var path = settings.GetEditorWebPath(EditorUserBuildSettings.activeBuildTarget);
            Application.OpenURL(PathUtility.Combine(Environment.CurrentDirectory, path));
        }
    }
}