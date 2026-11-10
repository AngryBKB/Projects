using UnityEngine;

namespace Framework.Core.Game
{
    public static class ScreenHelper
    {
        public static Vector2 GetScreenSize()
        {
            return SystemHelper.GetScreenSize();
        }

        public static float GetScreenAspect()
        {
            return SystemHelper.GetScreenAspect();
        }
        
        public static void SetScreenResolution(int width, int height)
        {
            if (Screen.width == width && Screen.height == height)
            {
                return;
            }

            Screen.SetResolution(width, height, false);
        }
    }
}