using System;

namespace Examples
{
    public static class Time
    {
        public static readonly DateTime dt19700101 = new DateTime(1970, 1, 1, 0, 0, 0); 
        
        public static double time;
        public static double lastTime;
        public static float deltaTime;
        public static float fixedDeltaTime;
        public static double timeSinceStartup;
    }
}