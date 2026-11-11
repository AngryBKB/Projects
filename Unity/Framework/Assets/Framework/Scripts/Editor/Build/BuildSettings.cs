using System;
using Framework.Core;
using UnityEditor;
using UnityEngine;
using SceneAsset = UnityEditor.SceneAsset;

namespace Framework.Editor
{
    [CreateAssetMenu(menuName = "Framework/Build/Settings", fileName = nameof(BuildSettings), order = 1)]
    public class BuildSettings : ScriptableObject
    {
        [SerializeField]
        private AssetSettings assetSettings;

        [SerializeField]
        private AssetImportSetting assetImportSetting;

        [SerializeField]
        private ShaderVariantSettings shaderVariantSettings;
        
        [SerializeField]
        private string buildPlayerPath = "BuildCaches/Packages";
        
        [SerializeField]
        private string editorWebPath = "../../Web/Server/Framework";
        
        [SerializeField]
        private SceneAsset[] buildScenes;
        
        public static BuildSettings GetDefault()
        {
            var settings = AssetDatabase.LoadAssetAtPath<BuildSettings>(DefaultBuildSettingsFile);
            if (settings == null)
            {
                throw new Exception("load default asset settings failed!");
            }
            
            return settings;
        }

        public const string DefaultBuildSettingsFile = "Assets/BuildSettings/" + nameof(BuildSettings) + ".asset";

        public AssetSettings GetAssetSettings()
        {
            return assetSettings;
        }
        
        public AssetImportSetting GetAssetImportSetting()
        {
            return assetImportSetting;
        }

        public ShaderVariantSettings GetShaderVariantSettings()
        {
            return shaderVariantSettings;
        }
        
        public string GetEditorWebPath(BuildTarget buildTarget)
        {
            return editorWebPath;
        }
        
        public string GetEditorWebUpdatesPath(BuildTarget buildTarget)
        {
            var platform = PlatformService.GetPlatformFrom(buildTarget);
            return StringUtility.Format("{0}/{1} {2}", editorWebPath, platform, AssetSettings.UpdatesPathSuffix);
        }

        public string[] GetBuildScenesPath()
        {
            var count = buildScenes.Length;
            var paths = new string[count];
            for (var i = 0; i < count; i++)
            {
                paths[i] = AssetDatabase.GetAssetPath(buildScenes[i]);
            }

            return paths;
        }
        
        public BuildPlayerOptions GetBuildPlayerOptions(BuildTarget buildTarget)
        {
            var options = new BuildPlayerOptions
            {
                scenes = GetBuildScenesPath(),
                target = buildTarget,
                locationPathName = GetBuildPlayerPath(buildTarget),
                targetGroup = UnityEditor.BuildPipeline.GetBuildTargetGroup(buildTarget),
            };
            
            var buildOptions = BuildOptions.None;
            var development = EditorUserBuildSettings.development;
            if (development)
            {
                buildOptions |= BuildOptions.Development;
                if (EditorUserBuildSettings.allowDebugging)
                {
                    buildOptions |= BuildOptions.AllowDebugging;
                }

                if (EditorUserBuildSettings.connectProfiler)
                {
                    buildOptions |= BuildOptions.ConnectWithProfiler;
                }

                if (EditorUserBuildSettings.buildWithDeepProfilingSupport)
                {
                    buildOptions |= BuildOptions.EnableDeepProfilingSupport;
                }
            }

// #if UNITY_2021_2_OR_NEWER
//             buildOptions |= BuildOptions.CleanBuildCache;
// #endif

            options.options = buildOptions;
            return options;
        }

        private string GetBuildPlayerPath(BuildTarget buildTarget)
        {
            var platform = PlatformService.GetPlatformFrom(buildTarget);
            var productName = PlayerSettings.productName;
            var dateTime = DateTimeOffset.UtcNow.ToLocalTime().ToString("yyyy_MM_dd_HH_mm_ss");
            var version = assetSettings.GetVersion();
            switch (platform)
            {
                case Platform.Windows:
                    return StringUtility.Format("{0}/{1}/{2}_{3}_{4}.exe", buildPlayerPath, platform, productName, dateTime, version);
                case Platform.Android:
                    return StringUtility.Format("{0}/{1}/{2}_{3}_{4}.apk", buildPlayerPath, platform, productName, dateTime, version);
                case Platform.iOS:
                    return StringUtility.Format("{0}/{1}/{2}_{3}_{4}.ipa", buildPlayerPath, platform, productName, dateTime, version);
                default:
                    throw new ArgumentOutOfRangeException(nameof(platform), platform, null);
            }
        }
    }
}