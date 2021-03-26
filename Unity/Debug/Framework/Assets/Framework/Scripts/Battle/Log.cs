using System;

namespace Framework.Battle
{
    public static class Log
    {
        public static void Debug(object message)
        {
            UnityEngine.Debug.Log(message);
        }

        public static void Warning(object message)
        {
            UnityEngine.Debug.LogWarning(message);
        }

        public static void Error(object message)
        {
            UnityEngine.Debug.LogError(message);
        }

        public static void Exception(Exception message)
        {
            UnityEngine.Debug.LogException(message);
        }
    }
}