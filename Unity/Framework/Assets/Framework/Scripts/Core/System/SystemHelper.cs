using System.Text;
using UnityEngine;

namespace Framework.Core
{
    public class SystemHelper
    {
        public static string SystemInfo
        {
            get
            {
                var builder = new StringBuilder();
                builder.AppendLine("System Info:");
                builder.AppendLine($"identifier:{Application.identifier}");
                builder.AppendLine($"Version:{Application.version}");
                builder.AppendLine($"RuntimePlatform:{Application.platform}");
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

                Log.Error($"not support system language: {Application.systemLanguage}");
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

            Log.Error($"not support language: {language}");
            return "";
        }
        
        public static void SetResolution(int width, int height)
        {
            Screen.SetResolution(width, height, false);
            Game.events.Dispatch(EventType.ScreenResolutionChanged);
        }
    }
}