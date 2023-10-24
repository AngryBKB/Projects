namespace Framework.Core
{
    public static class GameUtility
    {
        public static string GetDisplaySize(float value, string defaultValue = "")
        {
            if (value > 1048576)
            {
                return $"{value / 1048576:F1}MB";
            }

            if (value > 1024)
            {
                return $"{value / 1024:F1}KB";
            }

            if (value > 0)
            {
                return $"{value:f1}B";

            }

            return defaultValue;
        }
    }
}