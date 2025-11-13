using Framework.Logger;
using UnityEditor;
using UnityEngine;

namespace Framework.Core
{
    public static class SystemHelper
    {
        public static string appVersion
        {
            get
            {
                return Application.version;
            }
        }
        
        public static string systemInfo
        {
            get
            {
                var builder = StringUtility.GetSharedStringBuilder();
                builder.AppendLine("System Info:");
                builder.AppendFormat("Identifier:{0}\n", Application.identifier);
                builder.AppendFormat("Version:{0}\n", Application.version);
                builder.AppendFormat("RuntimePlatform:{0}\n", Application.platform);
                builder.AppendFormat("DeviceModel:{0}\n", SystemInfo.deviceModel);
                builder.AppendFormat("DeviceName:{0}\n", SystemInfo.deviceName);
                builder.AppendFormat("ScreenSize:(x:{0},y:{1})\n", Screen.width, Screen.height);
                builder.AppendFormat("ScreenAspect:{0}\n", (float) Screen.width / Screen.height);
                builder.AppendFormat("SafeArea:{0}\n", Screen.safeArea);
                return builder.ToString();
            }
        }

        public static Language systemLanguage
        {
            get
            {
                switch (Application.systemLanguage)
                {
                    case SystemLanguage.Chinese:
                    case SystemLanguage.ChineseSimplified:
                        return Language.ChineseSimplified;
                    case SystemLanguage.ChineseTraditional:
                        return Language.ChineseTraditional;
                    case SystemLanguage.English:
                        return Language.English;
                    case SystemLanguage.Japanese:
                        return Language.Japanese;
                }

                Log.ErrorFormat("not support system language: {0}", Application.systemLanguage);
                return Language.ChineseSimplified;
            }
        }
        
        public static string GetLanguageSuffix(Language language)
        {
            switch (language)
            {
                case Language.ChineseSimplified:
                    return "zh-cn";
                case Language.ChineseTraditional:
                    return "zh-hk";
                case Language.English:
                    return "en-us";
                case Language.Japanese:
                    return "ja-jp";
            }

            Log.ErrorFormat("not support language: {0}", language);
            return "";
        }

        public static Vector2 GetScreenSize()
        {
#if UNITY_EDITOR
            if (Application.isPlaying)
            {
                return GetScreenSizeRuntime();
            }

            var gameViewType = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView");
            var window = UnityEditor.EditorWindow.GetWindow(gameViewType);
            var methodInfo = gameViewType.GetMethod("GetPlayModeViewSize", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            var size = methodInfo.Invoke(window, null);
            return (Vector2) size;

#else
            return GetScreenSizeRuntime();
#endif
        }

        private static Vector2 GetScreenSizeRuntime()
        {
            return new Vector2(Screen.width, Screen.height);
        }
        
        public static void SetScreenResolution(int width, int height)
        {
            Screen.SetResolution(width, height, false);
            GameApplication.events.Dispatch(ScreenEventType.ScreenResolutionChanged);
        }

        public static float GetScreenAspect()
        {
            var size = GetScreenSize();
            return size.x / size.y;
        }
    }
}