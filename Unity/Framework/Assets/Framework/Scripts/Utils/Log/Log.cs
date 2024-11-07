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

        public static void Debug(string message)
        {
            logger.Log(LogType.Log, message);
        }

        [StringFormatMethod("format")]
        public static void Debug(string format, params object[] args)
        {
            logger.LogFormat(LogType.Log, format, args);
        }

        public static void Warning(object message)
        {
            logger.Log(LogType.Warning, message);
        }

        public static void Warning(string message)
        {
            logger.Log(LogType.Warning, message);
        }

        [StringFormatMethod("format")]
        public static void Warning(string format, params object[] args)
        {
            logger.LogFormat(LogType.Warning, format, args);
        }

        public static void Error(object message)
        {
            logger.Log(LogType.Error, message);
        }

        public static void Error(string message)
        {
            logger.Log(LogType.Error, message);
        }

        [StringFormatMethod("format")]
        public static void Error(string format, params object[] args)
        {
            logger.LogFormat(LogType.Error, format, args);
        }

        public static void Exception(Exception message)
        {
            logger.Log(LogType.Exception, message);
        }
    }
}