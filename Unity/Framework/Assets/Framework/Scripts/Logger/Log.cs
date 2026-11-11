using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Framework.Logger
{
    public static class Log
    {
        private static readonly ILogger defaultLogger;
        private static readonly List<ILogger> loggers = new List<ILogger>();
        
        static Log()
        {
            logEnabled = true;
            filterLogType = LogType.Debug;
            
#if UNITY_5_3_OR_NEWER
            defaultLogger = new UnityLogger();
#else
            defaultLogger = new ConsoleLogger();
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

        public static void AddLogger(ILogger logger)
        {
            loggers.Add(logger);
        }

        public static void RemoveLogger(ILogger logger)
        {
            loggers.Remove(logger);
        }

        private static void Emit(LogType logType, object message, string tag, object context)
        {
            var logEntry = new LogEntry(logType, message, tag, context, DateTime.Now);
            
            if (defaultLogger != null)
            {
                defaultLogger.Log(logEntry);
            }
            
            foreach (var logger in loggers)
            {
                logger.Log(logEntry);
            }
        }
        
        public static void Debug(object message)
        {
            Debug(message, null, null);
        }
        
        public static void Debug(object message, object context)
        {
            Debug(message, context, null);
        }

        public static void Debug(object message, object context, string tag)
        {
            if (!IsLogTypeAllowed(LogType.Debug))
            {
                return;
            }

            Emit(LogType.Debug, message, tag, context);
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
            Warning(message, null, null);
        }

        public static void Warning(object message, object context)
        {
            Warning(message, context, null);
        }

        public static void Warning(object message, object context, string tag)
        {
            if (!IsLogTypeAllowed(LogType.Warning))
            {
                return;
            }
            
            Emit(LogType.Warning, message, tag, context);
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
            Error(message, null, null);
        }
        
        public static void Error(object message, object context)
        {
            Error(message, context, null);
        }

        public static void Error(object message, object context, string tag)
        {
            if (!IsLogTypeAllowed(LogType.Error))
            {
                return;
            }
            
            Emit(LogType.Error, message, tag, context);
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
            Exception(message, null, null);
        }
        
        public static void Exception(object message, object context)
        {
            Exception(message, context, null);
        }

        public static void Exception(object message, object context, string tag)
        {
            if (!IsLogTypeAllowed(LogType.Exception))
            {
                return;
            }
            
            Emit(LogType.Exception, message, tag, context);
        }

        public static void Dispose()
        {
            var lastLoggers = new List<ILogger>(loggers);
            loggers.Clear();

            foreach (var logger in lastLoggers)
            {
                try
                {
                    logger.Dispose();

                }
                catch (Exception e)
                {
                    Exception(e);
                }
            }

            try
            {
                if (defaultLogger != null)
                {
                    defaultLogger.Dispose();
                }
            }
            catch (Exception e)
            {
                Exception(e);
            }
        }
    }
}