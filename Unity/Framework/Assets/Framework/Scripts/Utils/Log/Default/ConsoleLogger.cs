using System;

namespace Framework.Logger
{
    public class ConsoleLogger : ILogger
    {
        public bool logEnabled { get; set; }
        public LogType filterLogType { get; set; }
        public bool IsLogTypeAllowed(LogType logType)
        {
            if (logEnabled)
            {
                if (logType == LogType.Exception)
                {
                    return true;
                }
                
                if (filterLogType != LogType.Exception)
                {
                    return logType <= filterLogType;
                }
            }
            
            return false;
        }

        public ConsoleLogger()
        {
            logEnabled = true;
            filterLogType = LogType.Log;
        }

        public void Log(LogType logType, object message)
        {
            if (!IsLogTypeAllowed(logType))
            {
                return;
            }
            
            Console.WriteLine("{0}: {1}", logType, message);
        }
        
#if UNITY_5_3_OR_NEWER
        public void Log(LogType logType, object message, UnityEngine.Object context)
        {
            throw new NotImplementedException();
        }
#endif

        [JetBrains.Annotations.StringFormatMethod("format")]
        public void LogFormat(LogType logType, string format, params object[] args)
        {
            if (!IsLogTypeAllowed(logType))
            {
                return;
            }
            
            Console.WriteLine("{0}: {1}", logType, string.Format(format, args));
        }
    }
}