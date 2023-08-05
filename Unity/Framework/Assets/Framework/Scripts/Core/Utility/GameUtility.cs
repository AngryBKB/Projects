namespace Framework.Core
{
    public static class GameUtility
    {
        public static string GetDisplayFileSize(float value, string defaultValue = "")
        {
            if (value > 1048576)
            {
                return $"{value / 1048576:f1}MB";
            }

            if (value > 1024)
            {
                return $"{value / 1024:f1}KB";
            }

            if (value > 0)
            {
                return $"{value:f1}B";

            }

            return defaultValue;
        }
    }
}