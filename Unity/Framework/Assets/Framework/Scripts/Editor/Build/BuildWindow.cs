using System;
using Framework.Core;
using Framework.Logger;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Framework.Editor
{
    public class BuildWindow : EditorWindow
    {
        private Vector2 scrPos;

        [MenuItem("Tools/Assets/Build Window", priority = 2)]
        public static void Open()
        {
            var window = GetWindow(typeof(BuildWindow));
            window.titleContent = new GUIContent("Build Window");
            window.Show();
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
            GUILayout.Label("Shader");
            if (GUILayout.Button("Collect Shader Variants"))
            {
                EditorApplication.delayCall += CollectShaderVariants;
            }

            EditorGUILayout.Space();
            
            GUILayout.Label("HybridCLR");
            if (GUILayout.Button("Generate All"))
            {
                EditorApplication.delayCall += GenerateAll;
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
            
            EditorGUILayout.Space();

            GUILayout.Label("Scene");
            if (GUILayout.Button("Open Main Scene(Scenes/Main.unity)"))
            {
                EditorApplication.delayCall += () =>  OpenScene("Assets/Scenes/Main.unity");
            }

            if (GUILayout.Button("Open PackMain Scene(Scenes/PackMain.unity)"))
            {
                EditorApplication.delayCall += () => OpenScene("Assets/Scenes/PackMain.unity");
            }
            
            GUILayout.EndScrollView();
        }

        private static void ParseExcels()
        {
            var settings = BuildSettings.GetDefault().GetAssetSettings();
            ExcelHelper.ParseExcels(settings.rootEntryPath);
            AssetDatabase.Refresh();
            
            Log.Debug("Parse Excels Complete!");
        }

        private static void BuildAssetBundle(bool force = false)
        {
            var parameter = new BuildParameters
            {
                force = force,
                buildTarget = EditorUserBuildSettings.activeBuildTarget,
                assetSettings = BuildSettings.GetDefault().GetAssetSettings()
            };
            
            var builder = new AssetsBuilder();
            builder.Build(parameter);
            
            Log.Debug("Build AssetBundle Complete!");
        }

        private static void CopyAssetBundleToLoadPath()
        {
            BuildHelper.CopyAssetBundleToLoadPath(EditorUserBuildSettings.activeBuildTarget);
            AssetDatabase.Refresh();
            
            Log.Debug("Copy AssetBundle Complete!");
        }

        private static void ClearUpdatesAssetBundle()
        {
            BuildHelper.ClearUpdatesAssetBundle(EditorUserBuildSettings.activeBuildTarget);
            
            Log.Debug("Clear Updates AssetBundle Complete!");
        }

        private static void GenUpdatesAssetBundle()
        {
            BuildHelper.GenUpdatesAssetBundle(EditorUserBuildSettings.activeBuildTarget);
            
            Log.Debug("Gen Updates AssetBundle Complete!");
        }

        private static void ClearWebUpdatesAssetBundle()
        {
            BuildHelper.ClearWebUpdatesAssetBundle(EditorUserBuildSettings.activeBuildTarget);
            
            Log.Debug("Clear Web Updates AssetBundle Complete!");
        }
        
        private static void UploadUpdatesAssetBundleToWeb()
        {
            BuildHelper.UploadUpdatesAssetBundleToWeb(EditorUserBuildSettings.activeBuildTarget);
            
            Log.Debug("Upload Updates AssetBundle Complete!");
        }

        private static void CollectShaderVariants()
        {
            var collector = new ShaderVariantCollector();
            collector.Collect(EditorUserBuildSettings.activeBuildTarget);
            
            //Log.Debug("Collect Shader Variants Complete!");
        }

        private static void GenerateAll()
        {
            BuildSettings.GetDefault().GetAssetSettings().SetHybridSettingsForBuild();
            
            BuildHelper.HybridCLRGenerateAll(EditorUserBuildSettings.activeBuildTarget);
            Log.Debug("Generate All Complete!");
        }
        
        private static void BuildPlayer()
        {
            BuildHelper.BuildPlayer(EditorUserBuildSettings.activeBuildTarget);
            Log.Debug("Build Player Complete!");
        }

        private static void OpenWebPath()
        {
            var settings = BuildSettings.GetDefault();
            var path = settings.GetEditorWebPath(EditorUserBuildSettings.activeBuildTarget);
            Application.OpenURL(PathUtility.Combine(Environment.CurrentDirectory, path));
        }

        private static void OpenScene(string path)
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            }
        }
    }
}