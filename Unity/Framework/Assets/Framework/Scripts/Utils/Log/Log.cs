using System;
using JetBrains.Annotations;

namespace Framework.Logger
{
    public static class Log
    {
        public static ILogger logger { get; set; }
#if UNITY_5_3_OR_NEWER
            = new UnityLogger();
#else
            = new ConsoleLogger();
#endif

        public static bool logEnabled
        {
            get { return logger.logEnabled; }
            set { logger.logEnabled = value; }
        }

        public static LogType filterLogType
        {
            get { return logger.filterLogType; }
            set { logger.filterLogType = value; }
        }

        public static bool IsLogTypeAllowed(LogType logType)
        {
            return logger.IsLogTypeAllowed(logType);
        }

        public static void Debug(object message)
        {
            logger.Log(LogType.Log, message);
        }
        
#if UNITY_5_3_OR_NEWER
        public static void Debug(object message, UnityEngine.Object context)
        {
            logger.Log(LogType.Log, message, context);
        }
#endif

        [StringFormatMethod("format")]
        public static void DebugFormat(string format, params object[] args)
        {
            logger.LogFormat(LogType.Log, format, args);
        }

        public static void Warning(object message)
        {
            logger.Log(LogType.Warning, message);
        }

#if UNITY_5_3_OR_NEWER
        public static void Warning(object message, UnityEngine.Object context)
        {
            logger.Log(LogType.Warning, message, context);
        }
#endif
        
        [StringFormatMethod("format")]
        public static void WarningFormat(string format, params object[] args)
        {
            logger.LogFormat(LogType.Warning, format, args);
        }

        public static void Error(object message)
        {
            logger.Log(LogType.Error, message);
        }
        
        
#if UNITY_5_3_OR_NEWER
        public static void Error(object message, UnityEngine.Object context)
        {
            logger.Log(LogType.Error, message, context);
        }
#endif
        
        [StringFormatMethod("format")]
        public static void ErrorFormat(string format, params object[] args)
        {
            logger.LogFormat(LogType.Error, format, args);
        }

        public static void Exception(Exception message)
        {
            logger.Log(LogType.Exception, message);
        }
        
#if UNITY_5_3_OR_NEWER
        public static void Exception(object message, UnityEngine.Object context)
        {
            logger.Log(LogType.Exception, message, context);
        }
#endif
    }
}