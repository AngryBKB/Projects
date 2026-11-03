using System;
using JetBrains.Annotations;

namespace Framework.Logger
{
    public static class Log
    {
        private static ILogger logger { get; set; }
        
        static Log()
        {
            logEnabled = true;
            filterLogType = LogType.Debug;
#if UNITY_5_3_OR_NEWER
            logger = new UnityLogger();
#else
            logger = new ConsoleLogger();
#endif
        }

        public static bool logEnabled { get; set; }

        public static LogType filterLogType { get; set; }

        public static bool IsLogTypeAllowed(LogType logType)
        {
            if (logEnabled)
            {
                if (logType == LogType.Exception)
                {
                    return true;
                }
                
                if (filterLogType != LogType.Exception)
                {
                    return logType >= filterLogType;
                }
            }
            
            return false;
        }

        private static void Emit(LogType logType, object message, string tag, object context)
        {
            var logEntry = new LogEntry(logType, message, tag, context, DateTime.Now);
            logger.Log(logEntry);
        }
        
        public static void Debug(object message)
        {
            if (!IsLogTypeAllowed(LogType.Debug))
            {
                return;
            }

            Emit(LogType.Debug, message, null, null);
        }
        
        public static void Debug(object message, object context)
        {
            if (!IsLogTypeAllowed(LogType.Debug))
            {
                return;
            }
            
            Emit(LogType.Debug, message, null, context);
        }

        [StringFormatMethod("format")]
        public static void DebugFormat(string format, params object[] args)
        {
            if (!IsLogTypeAllowed(LogType.Debug))
            {
                return;
            }

            Emit(LogType.Debug, string.Format(format, args), null, null);
        }

        public static void Warning(object message)
        {
            if (!IsLogTypeAllowed(LogType.Warning))
            {
                return;
            }
            
            Emit(LogType.Warning, message, null, null);
        }

        public static void Warning(object message, object context)
        {
            if (!IsLogTypeAllowed(LogType.Warning))
            {
                return;
            }
            
            Emit(LogType.Warning, message, null, context);
        }
        
        [StringFormatMethod("format")]
        public static void WarningFormat(string format, params object[] args)
        {
            if (!IsLogTypeAllowed(LogType.Warning))
            {
                return;
            }
            
            Emit(LogType.Warning, string.Format(format, args), null, null);
        }

        public static void Error(object message)
        {
            if (!IsLogTypeAllowed(LogType.Error))
            {
                return;
            }
            
            Emit(LogType.Error, message, null, null);
        }
        
        public static void Error(object message, object context)
        {
            if (!IsLogTypeAllowed(LogType.Error))
            {
                return;
            }
            
            Emit(LogType.Error, message, null, context);
        }
        
        [StringFormatMethod("format")]
        public static void ErrorFormat(string format, params object[] args)
        {
            if (!IsLogTypeAllowed(LogType.Error))
            {
                return;
            }
            
            Emit(LogType.Error, string.Format(format, args), null, null);
        }

        public static void Exception(Exception message)
        {
            if (!IsLogTypeAllowed(LogType.Exception))
            {
                return;
            }
            
            Emit(LogType.Exception, message, null, null);
        }
        
        public static void Exception(object message, object context)
        {
            if (!IsLogTypeAllowed(LogType.Exception))
            {
                return;
            }
            
            Emit(LogType.Exception, message, null, context);
        }
    }
}