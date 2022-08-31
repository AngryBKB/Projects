using System;
using UnityEngine;

namespace Framework.Core
{
    public static class Log
    {
        public static bool logEnabled
        {
            get { return UnityEngine.Debug.unityLogger.logEnabled; }
            set { UnityEngine.Debug.unityLogger.logEnabled = value; }
        }

        public static LogType filterLogType
        {
            get { return UnityEngine.Debug.unityLogger.filterLogType; }
            set { UnityEngine.Debug.unityLogger.filterLogType = value; }
        }
        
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