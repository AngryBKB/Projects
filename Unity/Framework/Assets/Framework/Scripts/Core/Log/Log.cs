using System;
#if !Server
using UnityEngine;
#endif

namespace Framework.Core
{
#if Server
    public enum LogType
    {
        /// <summary>
        ///   <para>LogType used for Errors.</para>
        /// </summary>
        Error,

        /// <summary>
        ///   <para>LogType used for Warnings.</para>
        /// </summary>
        Warning,

        /// <summary>
        ///   <para>LogType used for regular log messages.</para>
        /// </summary>
        Log,
    }
#endif
    
    public static class Log
    {
#if Server
        public static bool logEnabled
        {
            get;
            set;
        } = true;

        public static LogType filterLogType
        {
            get;
            set;
        } = LogType.Log;

        public static void Debug(object message)
        {
            if (logEnabled && filterLogType >= LogType.Log)
            {
                Console.WriteLine(message);
            }
        }

        public static void Debug(string message)
        {
            if (logEnabled && filterLogType >= LogType.Log)
            {
                Console.WriteLine(message);
            }
        }
        
        public static void Debug(string format, params object[] args)
        {
            if (logEnabled && filterLogType >= LogType.Log)
            {
                Console.WriteLine(format, args);
            }
        }

        public static void Warning(object message)
        {
            if (logEnabled && filterLogType >= LogType.Warning)
            {
                Console.WriteLine(message);
            }
        }
        
        public static void Warning(string message)
        {
            if (logEnabled && filterLogType >= LogType.Warning)
            {
                Console.WriteLine(message);
            }
        }
        
        public static void Warning(string message, params object[] args)
        {
            if (logEnabled && filterLogType >= LogType.Warning)
            {
                Console.WriteLine(message, args);
            }
        }

        public static void Error(object message)
        {
            if (logEnabled && filterLogType >= LogType.Error)
            {
                Console.WriteLine(message);
            }
        }
        
        public static void Error(string message)
        {
            if (logEnabled && filterLogType >= LogType.Error)
            {
                Console.WriteLine(message);
            }
        }
        
        public static void Error(string message, params object[] args)
        {
            if (logEnabled && filterLogType >= LogType.Error)
            {
                Console.WriteLine(message, args);
            }
        }

        public static void Exception(Exception message)
        {
            if (logEnabled)
            {
                Console.WriteLine(message);
            }
        }
#else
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

        public static void Debug(string message)
        {
            unityLogger.Log(message);
        }
        
        [JetBrains.Annotations.StringFormatMethod("format")]
        public static void Debug(string format, params object[] args)
        {
            unityLogger.LogFormat(LogType.Log, format, args);
        }

        public static void Warning(object message)
        {
            unityLogger.Log(LogType.Warning, message);
        }

        public static void Warning(string message)
        {
            unityLogger.Log(LogType.Warning, message);
        }
        
        [JetBrains.Annotations.StringFormatMethod("format")]
        public static void Warning(string format, params object[] args)
        {
            unityLogger.LogFormat(LogType.Warning, format, args);
        }

        public static void Error(object message)
        {
            unityLogger.Log(LogType.Error, message);
        }

        public static void Error(string message)
        {
            unityLogger.Log(LogType.Error, message);
        }
        
        [JetBrains.Annotations.StringFormatMethod("format")]
        public static void Error(string format, params object[] args)
        {
            unityLogger.LogFormat(LogType.Error, format, args);
        }

        public static void Exception(Exception message)
        {
            unityLogger.Log(LogType.Exception, message);
        }
#endif
    }
}