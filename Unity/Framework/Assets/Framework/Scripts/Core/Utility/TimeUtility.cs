namespace Framework.Core
{
    public static class TimeUtility
    {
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

            var flag = false;
            var builder = StringUtility.sharedStringBuilder;
            builder.Clear();
            if (day > 0)
            {
                builder.Append(day);
                flag = true;
            }

            if (hour > 0)
            {
                if (flag)
                {
                    builder.Append(':');
                    if (hour < 10)
                    {
                        builder.Append('0');
                    }
                }

                builder.Append(hour);
                flag = true;
            }
            else if (flag)
            {
                builder.Append(":00");
            }
            
            if (min > 0)
            {
                if (flag)
                {
                    builder.Append(':');
                    if (min < 10)
                    {
                        builder.Append('0');
                    }
                }

                builder.Append(min);
                flag = true;
            }
            else if (flag)
            {
                builder.Append(":00");
            }
            
            if (sec > 0)
            {
                if (flag)
                {
                    builder.Append(':');
                    if (sec < 10)
                    {
                        builder.Append('0');
                    }
                }

                builder.Append(sec);
                //flag = true;
            }
            else if (flag)
            {
                builder.Append(":00");
            }

            return builder.ToString();
        }
    }
}