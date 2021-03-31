using UnityEngine;

namespace Framework.Core
{
    public static class ScreenHelper
    {
        public static void SetResolution(int width, int height)
        {
            Screen.SetResolution(width, height, false);
            EventManager.Dispatch(EventType.ScreenResolutionChanged);
        }
    }
}