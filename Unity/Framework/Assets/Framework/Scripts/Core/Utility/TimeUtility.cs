
using System.Text;

namespace Framework.Core
{
    public static class TimeUtility
    {
        private static readonly string[] timeStrings = new string[]
        {
            ":",
        };
        
        public static string GetDisplayTime(int time)
        {
            if (time <= 0)
            {
                return StringUtility.ToString(0);
            }

            var day = time / 86400;
            time %= 86400;
            var hour = time / 3600;
            time %= 3600;
            var min = time / 60;
            var sec = time % 60;

            var stringBuilder = StringUtility.sharedStringBuilder;
            stringBuilder.Clear();

            var flag = false;
            ConcatTime(stringBuilder, day, ref flag, false);
            ConcatTime(stringBuilder, hour, ref flag);
            ConcatTime(stringBuilder, min, ref flag);
            ConcatTime(stringBuilder, sec, ref flag);
            return stringBuilder.ToString();
        }
        
        private static void ConcatTime(StringBuilder stringBuilder, int value, ref bool flag, bool towDigit = true)
        {
            if (value > 0)
            {
                if (flag)
                {
                    stringBuilder.Append(timeStrings[0]);
                    if (towDigit && value < 10)
                    {
                        stringBuilder.Append(StringUtility.ToString(0));
                    }
                }

                stringBuilder.Append(StringUtility.ToString(value));
                flag = true;
            }
            else if (flag)
            {
                stringBuilder.Append(timeStrings[0]);
                var zero = StringUtility.ToString(0);
                stringBuilder.Append(zero);
                stringBuilder.Append(zero);
            }
        }
    }
}