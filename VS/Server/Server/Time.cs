using System;

namespace Examples
{
    public static class Time
    {
        private static readonly DateTime dt19700101 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public static TimeSpan timeZone;
        public static double time;
        public static double lastTime;
        public static float deltaTime;
        public static float fixedDeltaTime;
        private static double startTime;
        public static double timeSinceStartup;

        public static void Init()
        {
            startTime = GetUnixTime();
            time = startTime;
            lastTime = startTime;
            timeSinceStartup = 0;

            timeZone = DateTimeOffset.Now.Offset;
        }
        
        public static void Tick()
        {
            time = GetUnixTime();
            deltaTime = (float) (time - lastTime);
            lastTime = time;
            timeSinceStartup = time - startTime;
        }

        public static double GetUnixTime()
        {
            return (DateTimeOffset.UtcNow - DateTimeOffset.UnixEpoch).TotalSeconds;
        }

        public static DateTimeOffset GetDateTimeOffset(double seconds)
        {
            var dateTimeOffset = DateTimeOffset.UnixEpoch.AddSeconds(seconds).ToOffset(timeZone);
            return dateTimeOffset;
        }
    }
}