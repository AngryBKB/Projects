using Framework.Logger;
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
        
        public static string SystemInfo
        {
            get
            {
                var builder = StringUtility.GetSharedStringBuilder();
                builder.AppendLine("System Info:");
                builder.AppendFormat("Identifier:{0}\n", Application.identifier);
                builder.AppendFormat("Version:{0}\n", Application.version);
                builder.AppendFormat("RuntimePlatform:{0}\n", Application.platform);
                builder.AppendFormat("DeviceModel:{0}\n", UnityEngine.SystemInfo.deviceModel);
                builder.AppendFormat("DeviceName:{0}\n", UnityEngine.SystemInfo.deviceName);
                builder.AppendFormat("ScreenSize:(x:{0},y:{1})\n", Screen.width, Screen.height);
                builder.AppendFormat("ScreenAspect:{0}\n", (float)Screen.width / Screen.height);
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

                Log.Error("not support system language: {0}", Application.systemLanguage);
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

            Log.Error("not support language: {0}", language);
            return "";
        }
        
        public static void SetResolution(int width, int height)
        {
            Screen.SetResolution(width, height, false);
            Game.events.Dispatch(EventType.ScreenResolutionChanged);
        }
    }
}