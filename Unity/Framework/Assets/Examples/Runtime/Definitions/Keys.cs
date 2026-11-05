using System.Runtime.CompilerServices;

namespace Examples
{
    public static class Keys
    {
        public const string ScreenHorizontalOffset = "SettingsKey-ScreenHOffset";
        public const string ScreenVerticalOffset = "SettingsKey-ScreenVOffset";
        public const string SoundVolume = "SettingsKey-SoundVolume-{0}";

        public const string Player_IP = "Player-IP";
        public const string Player_Port = "Player-Port";
        public const string Player_Account = "Player-Account";
        public const string Player_Token = "Player-Token";
        public const string Player_ReconnectToken = "Player-ReconnectToken";

        public const string Resolution_Index = "Resolution-Index";


        [MethodImpl((MethodImplOptions)256)]
        public static string WithApplicationPath(this string key)
        {
#if UNITY_EDITOR
            return UnityEngine.Application.dataPath + key;
#else
            return key;
#endif
        }
    }
}