using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Framework.Core
{
    public static class PlatformService
    {
        public static Platform platform
        {
            get
            {
#if UNITY_EDITOR
                return GetPlatformFrom(EditorUserBuildSettings.activeBuildTarget);
#else
                return GetPlatformFrom(Application.platform);
#endif
            }
        }
        
        public static Platform GetPlatformFrom(RuntimePlatform runtimePlatform)
        {
            switch (runtimePlatform)
            {
                case RuntimePlatform.WindowsPlayer:
                case RuntimePlatform.WindowsEditor:
                    return Platform.Windows;
                case RuntimePlatform.Android:
                    return Platform.Android;
                case RuntimePlatform.IPhonePlayer:
                    return Platform.iOS;
                default:
                    return Platform.Unknown;
            }
        }
        
#if UNITY_EDITOR
        public static Platform buildPlatform
        {
            get
            {
                return GetPlatformFrom(EditorUserBuildSettings.activeBuildTarget);
            }
        }
        
        public static Platform GetPlatformFrom(BuildTarget buildTarget)
        {
            switch (buildTarget)
            {
                case BuildTarget.StandaloneWindows:
                case BuildTarget.StandaloneWindows64:
                    return Platform.Windows;
                case BuildTarget.Android:
                    return Platform.Android;
                case BuildTarget.iOS:
                    return Platform.iOS;
                default:
                    return Platform.Unknown;
            }
        }
#endif
    }
}