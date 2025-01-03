using System.Collections.Generic;
using UnityEngine;

namespace Examples
{
    public static class Settings
    {
        private static readonly List<Vector2> resolutions = new List<Vector2>(4)
        {
            new Vector2(2560, 1440),
            new Vector2(1920, 1080),
            new Vector2(1600, 900),
            new Vector2(1280, 720),
            new Vector2(960, 540),
        };
            
        public static Vector2 GetResolutionByIndex(int index)
        {
            return resolutions[index];
        }
        
        public static IReadOnlyList<Vector2> GetResolutions()
        {
            return resolutions;
        }
        
        public class Key
        {
            public const string ScreenHorizontalOffset = "SettingsKey-ScreenHOffset";
            public const string ScreenVerticalOffset = "SettingsKey-ScreenVOffset";
            public const string SoundVolume = "SettingsKey-SoundVolume-{0}";

            public const string Player_IP = "Player-IP";
            public const string Player_Port = "Player-Port";
            public const string Player_Account = "Player-Account";
            public const string Player_Password = "Player-Password";

            public const string Resolution_Index = "Resolution-Index";
        }
    }
}