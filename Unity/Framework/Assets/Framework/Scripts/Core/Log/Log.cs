using System;
using UnityEngine;

namespace Framework.Core
{
    public static class Log
    {
        private static readonly ILogger unityLogger = UnityEngine.Debug.unityLogger;
        
        public static bool logEnabled
        {
            get { return unityLogger.logEnabled; }
            set { unityLogger.logEnabled = value; }
        }

        public static LogType filterLogType
        {
            get { return unityLogger.filterLogType; }
            set { unityLogger.filterLogType = value; }
        }
        
        public static void Debug(object message)
        {
            unityLogger.Log(LogType.Log, message);
        }

        public static void Warning(object message)
        {
            unityLogger.Log(LogType.Warning, message);
        }

        public static void Error(object message)
        {
            unityLogger.Log(LogType.Error, message);
        }

        public static void Exception(Exception message)
        {
            unityLogger.Log(LogType.Exception, message);
        }
    }
}